using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Xml.Linq;
using InstallerClean.Helpers;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// The put-back task that runs Windows PowerShell (<see cref="PutBackTaskDefinition.PowerShellXml"/>),
/// run as the task runs it: the command and the arguments are read out of the task's XML and
/// started as they stand. Each test makes a temporary Installer folder whose path holds an
/// apostrophe, puts batch folders in the app's temporary folder inside it, runs the script and reads
/// the files and the exit code. The task folder in Task Scheduler is the test's own, deleted
/// when the test ends.
/// </summary>
public sealed class PutBackPowerShellTaskIntegrationTests : IDisposable
{
    private static readonly string PowerShellPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "WindowsPowerShell", "v1.0", "powershell.exe");

    private readonly string _root = Path.Combine(Path.GetTempPath(), "InstallerClean-test-O'PS-" + Guid.NewGuid().ToString("N"));
    private readonly string _installer;
    private readonly string _taskFolderName = "InstallerClean-tests-" + Guid.NewGuid().ToString("N");
    private readonly List<IDisposable> _held = [];

    // The event source the scripts write under: the test's own, never the app's, so a test
    // host gets no entry and no registration in the app's name. Deleted when the test ends.
    private readonly string _source = "ICTest" + Guid.NewGuid().ToString("N").Substring(0, 12);

    // The put-back's turn the scripts take: the test's own, never the app's, so a test never
    // waits for a put-back running on the machine, nor makes one wait.
    private readonly string _turn = @"Global\InstallerClean-test-turn-" + Guid.NewGuid().ToString("N");

    public PutBackPowerShellTaskIntegrationTests()
    {
        _installer = Path.Combine(_root, "Installer");
        Directory.CreateDirectory(_installer);
    }

    public void Dispose()
    {
        foreach (var held in _held) held.Dispose();
        try
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
        }
        finally
        {
            try
            {
                DeleteTestFolder(_taskFolderName);
            }
            finally
            {
                if (EventLog.SourceExists(_source)) EventLog.DeleteEventSource(_source);
            }
        }
    }

    private string TempFolder => Path.Combine(_installer, InHandFolders.FolderName);

    private static string NewBatch() => Guid.NewGuid().ToString("N");

    private string BatchFolder(string batch) => Path.Combine(TempFolder, batch);

    private string MakeBatchFolder(string batch)
    {
        var folder = BatchFolder(batch);
        Directory.CreateDirectory(folder);
        return folder;
    }

    private static byte[] Bytes(int seed, int length = 4096)
    {
        var bytes = new byte[length];
        new Random(seed).NextBytes(bytes);
        return bytes;
    }

    /// <summary>
    /// Runs what the task for <paramref name="batch"/> runs: the command and the arguments from the
    /// task's XML, started with no shell and no window, its entries written under
    /// <paramref name="eventSource"/>, or the test's own source where it is null, waiting
    /// <paramref name="turnWait"/> for the test's own turn, or the app's wait where it is null.
    /// Answers its exit code.
    /// </summary>
    private int RunTask(string batch, string? eventSource = null, TimeSpan? turnWait = null, string? turn = null,
        Func<string, string>? change = null)
    {
        var xml = PutBackTaskDefinition.PowerShellXml(
            PowerShellPath, _installer, _taskFolderName, batch, DateTime.Now, eventSource ?? _source, turn ?? _turn, turnWait);
        var exec = XDocument.Parse(xml).Descendants().Single(e => e.Name.LocalName == "Exec");
        var command = exec.Elements().Single(e => e.Name.LocalName == "Command").Value;
        var arguments = exec.Elements().Single(e => e.Name.LocalName == "Arguments").Value;
        Assert.StartsWith("\"", command, StringComparison.Ordinal);
        Assert.EndsWith("\"", command, StringComparison.Ordinal);
        if (change is not null) arguments = change(arguments);

        var start = new ProcessStartInfo(command.Substring(1, command.Length - 2), arguments)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        if (!process.WaitForExit(60_000))
        {
            try { process.Kill(); } catch (InvalidOperationException) { }
            Assert.Fail("The put-back script did not end within 60 seconds.");
        }
        process.WaitForExit();
        _ = output.Result;
        _errors = errors.Result;
        return process.ExitCode;
    }

    private string _errors = "";

    /// <summary>Asserts the exit code, carrying PowerShell's standard error from the last run in the failure message.</summary>
    private void AssertExit(int expected, int actual) =>
        Assert.True(expected == actual, "Expected exit " + expected + " but it was " + actual + ". PowerShell's standard error: " + _errors);

    private static void AssertBytes(byte[] expected, string path) =>
        Assert.True(expected.AsSpan().SequenceEqual(File.ReadAllBytes(path)), "The bytes of " + path + " are not those written.");

    [AdministratorFact]
    public void A_msi_and_a_msp_in_one_batch_go_back_with_their_bytes_and_the_batch_folder_and_the_apps_folder_go()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var msi = Bytes(1);
        var msp = Bytes(2, 9000);
        File.WriteAllBytes(Path.Combine(folder, "one.msi"), msi);
        File.WriteAllBytes(Path.Combine(folder, "two.msp"), msp);

        var exit = RunTask(batch);

        AssertExit(0, exit);
        AssertBytes(msi, Path.Combine(_installer, "one.msi"));
        AssertBytes(msp, Path.Combine(_installer, "two.msp"));
        Assert.False(Directory.Exists(folder));
        Assert.False(Directory.Exists(TempFolder));
    }

    [AdministratorFact]
    public void A_file_whose_name_is_taken_in_the_installer_folder_stays_in_the_batch_folder_and_nothing_is_replaced()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var kept = Bytes(3);
        var left = Bytes(4);
        File.WriteAllBytes(Path.Combine(_installer, "taken.msi"), kept);
        File.WriteAllBytes(Path.Combine(folder, "taken.msi"), left);

        var exit = RunTask(batch);

        AssertExit(1, exit);
        AssertBytes(kept, Path.Combine(_installer, "taken.msi"));
        AssertBytes(left, Path.Combine(folder, "taken.msi"));
        Assert.True(Directory.Exists(folder));
    }

    [AdministratorFact]
    public void With_no_source_registered_the_script_registers_it_against_the_Application_log_and_writes_3008_and_3009()
    {
        Assert.False(EventLog.SourceExists(_source));
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        File.WriteAllBytes(Path.Combine(folder, "back.msi"), Bytes(20));
        File.WriteAllBytes(Path.Combine(folder, "taken.msp"), Bytes(21));
        File.WriteAllBytes(Path.Combine(_installer, "taken.msp"), Bytes(22));
        var since = DateTime.UtcNow;

        var exit = RunTask(batch);

        AssertExit(2, exit);
        Assert.True(EventLog.SourceExists(_source));
        Assert.Equal("Application", EventLog.LogNameFromSourceName(_source, "."));
        Assert.Equal(
            new[]
            {
                "3008 Information: Put-back: put back into the Installer folder files an earlier Move or Delete had left in InstallerClean's temporary folder there: back.msi.",
                "3009 Warning: Put-back: did not put back into the Installer folder files an earlier Move or Delete had left in InstallerClean's temporary folder there; every scan tries again: taken.msp.",
            },
            EntriesOnceThere(_source, since, 2));
    }

    [AdministratorFact]
    public void With_nothing_to_write_the_script_registers_no_source()
    {
        Assert.False(EventLog.SourceExists(_source));
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);

        var exit = RunTask(batch);

        AssertExit(0, exit);
        Assert.False(Directory.Exists(folder));
        Assert.False(EventLog.SourceExists(_source));
    }

    [AdministratorFact]
    public void A_source_registered_against_another_log_gets_no_entry_and_stays_registered_there()
    {
        var suffix = Guid.NewGuid().ToString("N").Substring(0, 10);
        var source = "ICTest" + suffix;
        var log = "ICT" + suffix;
        EventLog.CreateEventSource(new EventSourceCreationData(source, log));
        try
        {
            // A control entry, read back from the other log before the run, so an empty
            // reading of that log after it is one the query could have filled.
            // Windows can refuse a write under a source registered moments before until it has
            // caught up, as EventLogWriter allows for, so the control write is tried again too.
            var since = DateTime.UtcNow;
            var deadline = Stopwatch.StartNew();
            while (true)
            {
                try
                {
                    EventLog.WriteEntry(source, "control", EventLogEntryType.Information, 1);
                    break;
                }
                catch (InvalidOperationException) when (deadline.Elapsed < TimeSpan.FromSeconds(30))
                {
                    Thread.Sleep(250);
                }
            }
            var control = new[] { "1 Information: control" };
            Assert.Equal(control, EntriesOnceThere(source, since, 1, log));

            var batch = NewBatch();
            var folder = MakeBatchFolder(batch);
            var msi = Bytes(23);
            File.WriteAllBytes(Path.Combine(folder, "back.msi"), msi);

            var exit = RunTask(batch, source);

            AssertExit(0, exit);
            AssertBytes(msi, Path.Combine(_installer, "back.msi"));
            Assert.Equal(log, EventLog.LogNameFromSourceName(source, "."));
            Assert.Equal(control, EntriesSince(source, since, log));
            Assert.Empty(EntriesSince(source, since));
        }
        finally
        {
            EventLog.Delete(log);
        }
    }

    /// <summary>
    /// <see cref="EntriesSince"/> once it holds at least <paramref name="count"/> entries, read
    /// every quarter second for up to 30 seconds, a log Windows does not know yet reading as
    /// none; whatever it holds at the end otherwise.
    /// </summary>
    private static string[] EntriesOnceThere(string source, DateTime since, int count, string log = "Application")
    {
        var deadline = Stopwatch.StartNew();
        while (true)
        {
            string[] found;
            try
            {
                found = EntriesSince(source, since, log);
            }
            catch (EventLogNotFoundException) when (deadline.Elapsed < TimeSpan.FromSeconds(30))
            {
                found = [];
            }
            if (found.Length >= count || deadline.Elapsed >= TimeSpan.FromSeconds(30)) return found;
            Thread.Sleep(250);
        }
    }

    /// <summary>
    /// The entries <paramref name="source"/> wrote to <paramref name="log"/> from
    /// <paramref name="since"/>, UTC, oldest first, each as its Event ID, its level and its one
    /// insertion string, which needs no message file to read.
    /// </summary>
    private static string[] EntriesSince(string source, DateTime since, string log = "Application")
    {
        var query = new EventLogQuery(log, PathType.LogName,
            $"*[System[Provider[@Name='{source}'] and TimeCreated[@SystemTime >= '{since.AddSeconds(-1):yyyy-MM-ddTHH:mm:ss.fffZ}']]]");
        var found = new List<string>();
        using var reader = new EventLogReader(query);
        for (var record = reader.ReadEvent(); record is not null; record = reader.ReadEvent())
        {
            using (record)
            {
                var level = (StandardEventLevel)(record.Level ?? 0) switch
                {
                    StandardEventLevel.Informational => "Information",
                    StandardEventLevel.Warning => "Warning",
                    _ => "Level " + record.Level,
                };
                found.Add($"{record.Id} {level}: {record.Properties[0].Value}");
            }
        }
        return found.ToArray();
    }

    [AdministratorFact]
    public void Without_the_turn_the_script_puts_nothing_back_writes_nothing_and_exits_75()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var msi = Bytes(30);
        File.WriteAllBytes(Path.Combine(folder, "waits.msi"), msi);

        var held = new PutBackTurn(_turn).Take(CancellationToken.None);
        Assert.NotNull(held);
        int exit;
        try
        {
            exit = RunTask(batch, turnWait: TimeSpan.FromSeconds(1));
        }
        finally
        {
            held!.Dispose();
        }

        AssertExit(CliExitCode.Transient, exit);
        AssertBytes(msi, Path.Combine(folder, "waits.msi"));
        Assert.False(File.Exists(Path.Combine(_installer, "waits.msi")));
        Assert.False(EventLog.SourceExists(_source));
    }

    [AdministratorFact]
    public void A_turn_Windows_will_not_open_or_make_is_gone_on_without_and_the_file_goes_back()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var msi = Bytes(36);
        File.WriteAllBytes(Path.Combine(folder, "unturned.msi"), msi);

        // A backslash past the namespace's own names no folder Windows has for objects, so
        // the open and the make are both refused.
        var exit = RunTask(batch, turnWait: TimeSpan.FromSeconds(1), turn: _turn + @"\no-such-folder");

        AssertExit(0, exit);
        AssertBytes(msi, Path.Combine(_installer, "unturned.msi"));
    }

    [AdministratorFact]
    public void A_turn_whose_holder_ended_without_letting_it_go_is_taken_and_the_file_goes_back()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var msi = Bytes(31);
        File.WriteAllBytes(Path.Combine(folder, "abandoned.msi"), msi);

        // A handle of the test's own keeps the mutex in being once its owner's thread has ended.
        using var kept = new Mutex(false, _turn);
        IDisposable? owned = null;
        var owner = new Thread(() => owned = new PutBackTurn(_turn).Take(CancellationToken.None));
        owner.Start();
        owner.Join();
        Assert.NotNull(owned);

        var exit = RunTask(batch, turnWait: TimeSpan.FromSeconds(5));

        AssertExit(0, exit);
        AssertBytes(msi, Path.Combine(_installer, "abandoned.msi"));
    }

    [AdministratorFact]
    public void The_script_waits_for_the_turn_and_lets_it_go_before_it_ends()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        File.WriteAllBytes(Path.Combine(folder, "back.msi"), Bytes(32));

        // Kept in being past the script's run by a handle of the test's own, so the wait below
        // is on the mutex the script took.
        using var kept = new Mutex(false, _turn);
        using var release = new ManualResetEventSlim();
        using var had = new ManualResetEventSlim();
        IDisposable? held = null;
        var holder = new Thread(() =>
        {
            held = new PutBackTurn(_turn).Take(CancellationToken.None);
            had.Set();
            release.Wait();
            held?.Dispose();
        });
        holder.Start();
        Assert.True(had.Wait(TimeSpan.FromSeconds(10)));
        Assert.NotNull(held);
        var letGo = new Timer(_ => release.Set(), null, TimeSpan.FromSeconds(3), Timeout.InfiniteTimeSpan);
        var timer = Stopwatch.StartNew();

        int exit;
        using (letGo) exit = RunTask(batch, turnWait: TimeSpan.FromSeconds(30));
        holder.Join();

        AssertExit(0, exit);
        Assert.True(timer.Elapsed >= TimeSpan.FromSeconds(3), "The script ended in " + timer.Elapsed + ", before the turn was let go.");
        Assert.True(File.Exists(Path.Combine(_installer, "back.msi")));
        // Free and not abandoned: a mutex its owner's process ended holding throws here.
        Assert.True(kept.WaitOne(0), "The turn is still held.");
        kept.ReleaseMutex();
    }

    [AdministratorFact]
    public void Without_the_turn_the_script_still_deletes_its_own_task_where_its_batch_folder_is_gone()
    {
        var batch = NewBatch();
        var other = MakeBatchFolder(NewBatch());
        File.WriteAllBytes(Path.Combine(other, "other.msi"), Bytes(33));
        var taskFolder = new TaskSchedulerFolder(_taskFolderName);
        taskFolder.Register(PutBackTaskNames.For(batch), ExeTaskDefinition.Xml(@"C:\Windows\System32\whoami.exe", DateTime.Now));

        var held = new PutBackTurn(_turn).Take(CancellationToken.None);
        Assert.NotNull(held);
        int exit;
        try
        {
            exit = RunTask(batch, turnWait: TimeSpan.FromSeconds(1));
        }
        finally
        {
            held!.Dispose();
        }

        AssertExit(CliExitCode.Transient, exit);
        Assert.True(File.Exists(Path.Combine(other, "other.msi")));
        Assert.DoesNotContain(PutBackTaskNames.For(batch), taskFolder.TaskNames() ?? []);
    }

    [AdministratorFact]
    public void A_folder_of_the_files_name_in_the_installer_folder_takes_nothing_into_itself()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var left = Bytes(5);
        var inTheWay = Path.Combine(_installer, "folder.msi");
        Directory.CreateDirectory(inTheWay);
        File.WriteAllBytes(Path.Combine(folder, "folder.msi"), left);

        var exit = RunTask(batch);

        AssertExit(1, exit);
        AssertBytes(left, Path.Combine(folder, "folder.msi"));
        Assert.Empty(Directory.GetFileSystemEntries(inTheWay));
        Assert.True(Directory.Exists(folder));
    }

    [AdministratorFact]
    public void One_file_back_and_one_name_taken_in_the_same_run_exits_with_2()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var back = Bytes(6);
        var left = Bytes(7);
        var kept = Bytes(8);
        File.WriteAllBytes(Path.Combine(folder, "back.msi"), back);
        File.WriteAllBytes(Path.Combine(folder, "taken.msp"), left);
        File.WriteAllBytes(Path.Combine(_installer, "taken.msp"), kept);

        var exit = RunTask(batch);

        AssertExit(2, exit);
        AssertBytes(back, Path.Combine(_installer, "back.msi"));
        Assert.False(File.Exists(Path.Combine(folder, "back.msi")));
        AssertBytes(left, Path.Combine(folder, "taken.msp"));
        AssertBytes(kept, Path.Combine(_installer, "taken.msp"));
    }

    [AdministratorFact]
    public void A_hidden_msi_goes_back()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var path = Path.Combine(folder, "hidden.msi");
        var bytes = Bytes(9);
        File.WriteAllBytes(path, bytes);
        File.SetAttributes(path, FileAttributes.Hidden);

        var exit = RunTask(batch);

        AssertExit(0, exit);
        AssertBytes(bytes, Path.Combine(_installer, "hidden.msi"));
        Assert.False(Directory.Exists(folder));
    }

    [AdministratorFact]
    public void An_empty_probe_file_is_deleted_and_a_non_empty_one_of_that_name_and_a_txt_file_are_left_and_the_run_exits_with_1()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var emptyProbe = Path.Combine(folder, "InstallerClean-" + Guid.NewGuid().ToString("N") + ".tmp");
        var filledProbe = Path.Combine(folder, "InstallerClean-" + Guid.NewGuid().ToString("N") + ".tmp");
        var text = Path.Combine(folder, "notes.txt");
        File.WriteAllBytes(emptyProbe, []);
        File.WriteAllBytes(filledProbe, Bytes(10, 16));
        File.WriteAllBytes(text, Bytes(11, 16));

        var exit = RunTask(batch);

        AssertExit(1, exit);
        Assert.False(File.Exists(emptyProbe));
        Assert.Equal(16, new FileInfo(filledProbe).Length);
        Assert.Equal(16, new FileInfo(text).Length);
        Assert.True(Directory.Exists(folder));
    }

    [AdministratorFact]
    public void Files_of_two_batch_folders_both_go_back_because_the_sweep_is_of_every_batch_folder()
    {
        var first = NewBatch();
        var second = NewBatch();
        var firstFolder = MakeBatchFolder(first);
        var secondFolder = MakeBatchFolder(second);
        var a = Bytes(12);
        var b = Bytes(13);
        File.WriteAllBytes(Path.Combine(firstFolder, "a.msi"), a);
        File.WriteAllBytes(Path.Combine(secondFolder, "b.msp"), b);

        var exit = RunTask(first);

        AssertExit(0, exit);
        AssertBytes(a, Path.Combine(_installer, "a.msi"));
        AssertBytes(b, Path.Combine(_installer, "b.msp"));
        Assert.False(Directory.Exists(TempFolder));
    }

    [AdministratorFact]
    public void A_file_held_open_sharing_nothing_stays_where_it_is_and_the_run_exits_with_1()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var path = Path.Combine(folder, "held.msi");
        File.WriteAllBytes(path, Bytes(14));
        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None);
        _held.Add(stream);

        var exit = RunTask(batch);
        stream.Dispose();

        AssertExit(1, exit);
        Assert.True(File.Exists(path));
        Assert.False(File.Exists(Path.Combine(_installer, "held.msi")));
        Assert.True(Directory.Exists(folder));
    }

    /// <summary>
    /// A batch running now, as the app's own runs: its folder held, and <paramref name="name"/>
    /// set aside in it and held sharing nothing. Both holds are let go when the test ends.
    /// </summary>
    private IInHandBatch RunningBatch(string name)
    {
        var path = Path.Combine(_installer, name);
        File.WriteAllBytes(path, Bytes(60));
        var batch = new HandleInHandFolder().OpenBatch(_installer, out var code);
        Assert.True(batch is not null, $"the batch's folder could not be made: {code}");
        var hold = batch!.Hold(path);
        Assert.Equal(HoldOutcome.Held, hold.Outcome);
        Assert.True(hold.File!.TakeOut(out _));
        // The file first, then the batch.
        _held.Add(hold.File);
        _held.Add(batch);
        return batch;
    }

    [AdministratorFact]
    public void A_running_batchs_file_is_not_called_left_and_is_not_touched()
    {
        var since = DateTime.UtcNow;
        var batch = RunningBatch("running.msi");
        var path = Path.Combine(batch.Folder, "running.msi");

        var exit = RunTask(batch.Name);

        AssertExit(0, exit);
        Assert.True(File.Exists(path));
        Assert.False(File.Exists(Path.Combine(_installer, "running.msi")));
        Assert.True(Directory.Exists(batch.Folder));
        Assert.Empty(EntriesSince(_source, since));
    }

    [AdministratorFact]
    public void A_file_whose_name_is_taken_is_called_left_even_where_its_batchs_folder_is_held()
    {
        var since = DateTime.UtcNow;
        var batch = RunningBatch("running.msi");
        var path = Path.Combine(batch.Folder, "taken.msi");
        File.WriteAllBytes(path, Bytes(61));
        File.WriteAllBytes(Path.Combine(_installer, "taken.msi"), Bytes(62));

        var exit = RunTask(batch.Name);

        AssertExit(1, exit);
        Assert.True(File.Exists(path));
        var entry = Assert.Single(EntriesOnceThere(_source, since, 1));
        Assert.Contains("taken.msi", entry, StringComparison.Ordinal);
        Assert.DoesNotContain("running.msi", entry, StringComparison.Ordinal);
    }

    [AdministratorFact]
    public void A_running_batchs_file_whose_name_is_taken_is_not_called_left()
    {
        var since = DateTime.UtcNow;
        var batch = RunningBatch("running.msi");
        File.WriteAllBytes(Path.Combine(_installer, "running.msi"), Bytes(67));

        var exit = RunTask(batch.Name);

        AssertExit(0, exit);
        Assert.True(File.Exists(Path.Combine(batch.Folder, "running.msi")));
        Assert.Empty(EntriesSince(_source, since));
    }

    [AdministratorFact]
    public void The_apps_folder_removed_before_it_is_read_is_no_stop()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        File.WriteAllBytes(Path.Combine(folder, "taken.msi"), Bytes(68));
        File.WriteAllBytes(Path.Combine(_installer, "taken.msi"), Bytes(69));

        var exit = RunTaskWith(batch, "try{foreach($d in @(Get-ChildItem -LiteralPath $t -Directory -Force -ErrorAction Stop)){",
            "Remove-Item -LiteralPath " + Quoted(TempFolder) + " -Recurse;");

        AssertExit(0, exit);
        Assert.False(Directory.Exists(TempFolder));
    }

    // Where the put-back is over and the reading of what it left has not begun.
    private const string BeforeTheReading = "$q=1;if(-not (Test-Path -LiteralPath $t))";

    /// <summary><see cref="RunTask"/> with <paramref name="step"/> run just before <paramref name="marker"/>.</summary>
    private int RunTaskWith(string batch, string marker, string step) =>
        RunTask(batch, change: arguments =>
        {
            Assert.Contains(marker, arguments, StringComparison.Ordinal);
            return arguments.Replace(marker, step + marker);
        });

    private static string Quoted(string path) => "'" + path.Replace("'", "''") + "'";

    [AdministratorFact]
    public void A_file_a_running_batch_set_aside_after_the_put_back_listed_its_folder_is_not_called_left()
    {
        var since = DateTime.UtcNow;
        var batch = RunningBatch("running.msi");
        var late = Path.Combine(batch.Folder, "late.msi");

        var exit = RunTaskWith(batch.Name, BeforeTheReading, "$null=New-Item -ItemType File -Path " + Quoted(late) + ";");

        AssertExit(0, exit);
        Assert.True(File.Exists(late));
        Assert.Empty(EntriesSince(_source, since));
    }

    // A file a running batch puts back before the put-back's move or open, and takes out
    // again before the reading, is that batch's.
    [AdministratorFact]
    public void A_file_the_move_finds_gone_from_a_held_folder_and_there_again_is_not_called_left() =>
        GoneAtTheTryAndBackIsNotCalledLeft("try{[IO.File]::Move($f.FullName,$n);", nameTaken: false);

    [AdministratorFact]
    public void A_file_the_open_finds_gone_from_a_held_folder_and_there_again_is_not_called_left() =>
        GoneAtTheTryAndBackIsNotCalledLeft("try{[IO.File]::Open($f.FullName,", nameTaken: true);

    private void GoneAtTheTryAndBackIsNotCalledLeft(string beforeTheTry, bool nameTaken)
    {
        var since = DateTime.UtcNow;
        var batch = RunningBatch("running.msi");
        var back = Path.Combine(batch.Folder, "back.msi");
        File.WriteAllBytes(back, Bytes(61));
        if (nameTaken) File.WriteAllBytes(Path.Combine(_installer, "back.msi"), Bytes(62));

        var exit = RunTask(batch.Name, change: arguments =>
        {
            Assert.Contains(beforeTheTry, arguments, StringComparison.Ordinal);
            Assert.Contains(BeforeTheReading, arguments, StringComparison.Ordinal);
            return arguments
                .Replace(beforeTheTry, "if($f.Name -eq 'back.msi'){Remove-Item -LiteralPath $f.FullName};" + beforeTheTry)
                .Replace(BeforeTheReading, "$null=New-Item -ItemType File -Path " + Quoted(back) + ";" + BeforeTheReading);
        });

        AssertExit(0, exit);
        Assert.True(File.Exists(back));
        Assert.Empty(EntriesSince(_source, since));
    }

    [AdministratorFact]
    public void A_file_gone_between_the_reading_of_its_folder_and_its_own_check_is_not_called_left()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var path = Path.Combine(folder, "taken.msi");
        File.WriteAllBytes(path, Bytes(63));
        File.WriteAllBytes(Path.Combine(_installer, "taken.msi"), Bytes(64));

        var exit = RunTaskWith(batch, "foreach($f in $cf){if($fl){", "Remove-Item -LiteralPath " + Quoted(path) + ";");

        AssertExit(0, exit);
        Assert.False(File.Exists(path));
    }

    [AdministratorFact]
    public void A_batchs_folder_removed_before_it_is_read_is_no_stop()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var path = Path.Combine(folder, "taken.msi");
        File.WriteAllBytes(path, Bytes(65));
        File.WriteAllBytes(Path.Combine(_installer, "taken.msi"), Bytes(66));

        var exit = RunTaskWith(batch, "$cf=@();try{",
            "Remove-Item -LiteralPath " + Quoted(folder) + " -Recurse;");

        AssertExit(0, exit);
        Assert.False(Directory.Exists(folder));
    }

    /// <summary>
    /// Runs <paramref name="script"/> in Windows PowerShell in Constrained Language Mode: the
    /// first line of its input puts the session in that mode, and the second, read after it,
    /// is the script. Answers the exit code and what it printed.
    /// </summary>
    private (int Exit, string Output) RunConstrained(string script)
    {
        var start = new ProcessStartInfo(PowerShellPath, "-NoProfile -NonInteractive -Command -")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        process.StandardInput.WriteLine("$ExecutionContext.SessionState.LanguageMode='ConstrainedLanguage'");
        process.StandardInput.WriteLine(script);
        process.StandardInput.Close();
        if (!process.WaitForExit(60_000))
        {
            try { process.Kill(); } catch (InvalidOperationException) { }
            Assert.Fail("Windows PowerShell did not end within 60 seconds.");
        }
        process.WaitForExit();
        _errors = errors.Result;
        return (process.ExitCode, output.Result.Trim());
    }

    [AdministratorFact]
    public void In_constrained_language_mode_a_running_batchs_file_is_called_left()
    {
        // The control: a .NET call the script makes in Full Language is refused here.
        var control = RunConstrained("try{$null=[IO.File]::Exists('x');'allowed'}catch{'refused'}");
        Assert.Equal("refused", control.Output);
        var batch = RunningBatch("running.msi");

        var run = RunConstrained(PutBackTaskDefinition.PowerShellScript(
            _installer, _taskFolderName, batch.Name, _source, _turn));

        AssertExit(1, run.Exit);
        Assert.True(File.Exists(Path.Combine(batch.Folder, "running.msi")));
    }

    [AdministratorFact]
    public void The_task_of_a_batch_whose_files_all_went_back_is_gone_from_its_task_folder()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        File.WriteAllBytes(Path.Combine(folder, "gone.msi"), Bytes(15));
        var taskFolder = new TaskSchedulerFolder(_taskFolderName);
        taskFolder.Register(PutBackTaskNames.For(batch), ExeTaskDefinition.Xml(@"C:\Windows\System32\whoami.exe", DateTime.Now));
        Assert.Contains(PutBackTaskNames.For(batch), taskFolder.TaskNames()!);

        var exit = RunTask(batch);

        AssertExit(0, exit);
        Assert.DoesNotContain(PutBackTaskNames.For(batch), taskFolder.TaskNames() ?? []);
    }

    /// <summary>
    /// Denies everyone the rights each of <paramref name="denials"/> names on its folder while
    /// <paramref name="run"/> runs, and takes each denial off again whatever happens.
    /// </summary>
    private static T Denied<T>(IEnumerable<(string Folder, System.Security.AccessControl.FileSystemRights Rights)> denials, Func<T> run)
    {
        var everyone = new System.Security.Principal.SecurityIdentifier(System.Security.Principal.WellKnownSidType.WorldSid, null);
        var made = new List<(string, System.Security.AccessControl.FileSystemAccessRule)>();
        try
        {
            foreach (var (folder, rights) in denials)
            {
                var rule = new System.Security.AccessControl.FileSystemAccessRule(
                    everyone, rights, System.Security.AccessControl.AccessControlType.Deny);
                // Recorded before it is written, so a write that fails part way is still
                // taken off; taking off a rule that is not there changes nothing.
                made.Add((folder, rule));
                var security = Directory.GetAccessControl(folder);
                security.AddAccessRule(rule);
                Directory.SetAccessControl(folder, security);
            }
            return run();
        }
        finally
        {
            // The innermost folder first, each on its own, so one that fails leaves none of
            // the others denied; the first failure is thrown once all are tried.
            Exception? failed = null;
            for (var at = made.Count - 1; at >= 0; at--)
            {
                var (folder, rule) = made[at];
                try
                {
                    var security = Directory.GetAccessControl(folder);
                    security.RemoveAccessRule(rule);
                    Directory.SetAccessControl(folder, security);
                }
                catch (Exception ex)
                {
                    failed ??= ex;
                }
            }
            if (failed is not null) throw new InvalidOperationException("A denial on the test's folders was not taken off.", failed);
        }
    }

    private const System.Security.AccessControl.FileSystemRights NoLook =
        System.Security.AccessControl.FileSystemRights.ReadAttributes | System.Security.AccessControl.FileSystemRights.ListDirectory;

    [AdministratorFact]
    public void The_task_of_a_batch_whose_folder_and_the_apps_folder_will_not_be_read_stays_and_the_run_exits_with_1()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        File.WriteAllBytes(Path.Combine(folder, "unread.msi"), Bytes(34));
        var taskFolder = new TaskSchedulerFolder(_taskFolderName);
        taskFolder.Register(PutBackTaskNames.For(batch), ExeTaskDefinition.Xml(@"C:\Windows\System32\whoami.exe", DateTime.Now));

        // The app's folder will not list and the batch's folder's own attributes will not
        // read, so a look at the batch's folder by its path finds nothing, as for a folder
        // gone, while the Installer folder lists and shows the app's folder there.
        var exit = Denied(
            [(TempFolder, System.Security.AccessControl.FileSystemRights.ListDirectory), (folder, NoLook)],
            () => RunTask(batch));

        AssertExit(1, exit);
        Assert.True(File.Exists(Path.Combine(folder, "unread.msi")));
        Assert.Contains(PutBackTaskNames.For(batch), taskFolder.TaskNames()!);
    }

    [AdministratorFact]
    public void Where_the_installer_folder_and_the_apps_folder_will_not_be_read_the_task_stays_and_the_run_exits_with_1()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        File.WriteAllBytes(Path.Combine(folder, "unread.msi"), Bytes(35));
        var taskFolder = new TaskSchedulerFolder(_taskFolderName);
        taskFolder.Register(PutBackTaskNames.For(batch), ExeTaskDefinition.Xml(@"C:\Windows\System32\whoami.exe", DateTime.Now));

        // Nothing on the way to the file will list or show its attributes, so a look at the
        // app's folder by its path finds nothing, as for a folder gone.
        var exit = Denied(
            [(_installer, System.Security.AccessControl.FileSystemRights.ListDirectory), (TempFolder, NoLook), (folder, NoLook)],
            () => RunTask(batch));

        AssertExit(1, exit);
        Assert.True(File.Exists(Path.Combine(folder, "unread.msi")));
        Assert.Contains(PutBackTaskNames.For(batch), taskFolder.TaskNames()!);
    }

    [AdministratorFact]
    public void The_task_of_a_batch_with_a_file_left_stays_in_its_task_folder()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        File.WriteAllBytes(Path.Combine(_installer, "taken.msi"), Bytes(16));
        File.WriteAllBytes(Path.Combine(folder, "taken.msi"), Bytes(17));
        var taskFolder = new TaskSchedulerFolder(_taskFolderName);
        taskFolder.Register(PutBackTaskNames.For(batch), ExeTaskDefinition.Xml(@"C:\Windows\System32\whoami.exe", DateTime.Now));

        var exit = RunTask(batch);

        AssertExit(1, exit);
        Assert.Contains(PutBackTaskNames.For(batch), taskFolder.TaskNames()!);
    }

    [AdministratorFact]
    public void The_PowerShell_task_registered_with_Task_Scheduler_runs_as_SYSTEM_and_puts_back()
    {
        var batch = NewBatch();
        var folder = MakeBatchFolder(batch);
        var back = Bytes(18);
        var left = Bytes(19);
        var kept = Bytes(20);
        File.WriteAllBytes(Path.Combine(folder, "back.msi"), back);
        File.WriteAllBytes(Path.Combine(folder, "taken.msi"), left);
        File.WriteAllBytes(Path.Combine(_installer, "taken.msi"), kept);
        var taskName = PutBackTaskNames.For(batch);
        var taskFolder = new TaskSchedulerFolder(_taskFolderName);
        // SYSTEM reads and writes the runner's temporary folder, which holds the test's files.
        // The task makes the test's own turn as SYSTEM, and writes under the test's own source.
        taskFolder.Register(taskName,
            PutBackTaskDefinition.PowerShellXml(PowerShellPath, _installer, _taskFolderName, batch, DateTime.Now, _source, _turn));
        var started = DateTime.Now.AddSeconds(-2);

        object? Fetch(object service)
        {
            var f = TaskSchedulerFolder.Call(service, "GetFolder", @"\" + _taskFolderName);
            try
            {
                return TaskSchedulerFolder.Call(f, "GetTask", taskName);
            }
            finally
            {
                TaskSchedulerFolder.Release(f);
            }
        }

        TaskSchedulerFolder.WithService(service =>
        {
            var task = Fetch(service)!;
            try
            {
                TaskSchedulerFolder.Call(task, "Run", (object?)null);
            }
            finally
            {
                TaskSchedulerFolder.Release(task);
            }
            return true;
        });

        var result = -1;
        var finished = false;
        var deadline = DateTime.UtcNow.AddSeconds(60);
        while (DateTime.UtcNow < deadline)
        {
            Thread.Sleep(500);
            (var state, var lastRun, result) = TaskSchedulerFolder.WithService(service =>
            {
                var task = Fetch(service)!;
                try
                {
                    return ((int)TaskSchedulerFolder.Get(task, "State"), (DateTime)TaskSchedulerFolder.Get(task, "LastRunTime"),
                        (int)TaskSchedulerFolder.Get(task, "LastTaskResult"));
                }
                finally
                {
                    TaskSchedulerFolder.Release(task);
                }
            });
            // State 4 is TASK_STATE_RUNNING.
            if (state != 4 && lastRun > started)
            {
                finished = true;
                break;
            }
        }

        Assert.True(finished, "The task did not finish within 60 seconds.");
        Assert.True(result == 2, "LastTaskResult was " + result + ", not 2.");
        AssertBytes(back, Path.Combine(_installer, "back.msi"));
        AssertBytes(left, Path.Combine(folder, "taken.msi"));
        AssertBytes(kept, Path.Combine(_installer, "taken.msi"));
        Assert.Contains(taskName, taskFolder.TaskNames()!);
    }

    [AdministratorFact]
    public void Windows_PowerShell_as_the_runner_finds_it_passes_the_permissions_rule_and_ends_in_powershell_exe()
    {
        var target = PutBackTaskTarget.OfPowerShell();

        // A refusal says what it fell on, so a runner whose permissions differ from a stock PC's shows which.
        Assert.True(target.Refusal == PutBackTaskTargetRefusal.None, $"{target.Refusal}: {target.Because} {target.Why}");
        Assert.NotNull(target.CommandLine);
        Assert.EndsWith("powershell.exe", target.CommandLine, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Deletes the test's folder under the root of Task Scheduler's library, with every task in
    /// it first: Task Scheduler deletes only an empty folder, and a test whose batch keeps a file
    /// keeps its task. A folder that is not there is not an error.
    /// </summary>
    private static void DeleteTestFolder(string name)
    {
        // Each task's delete is tried, and the folder's after them, whichever refuses: the
        // first refusal is raised once every delete has been tried.
        var folder = new TaskSchedulerFolder(name);
        Exception? first = null;
        foreach (var task in folder.TaskNames() ?? Array.Empty<string>())
        {
            try
            {
                folder.DeleteTask(task);
            }
            catch (Exception ex)
            {
                first ??= ex;
            }
        }

        try
        {
            DeleteEmptyTestFolder(name);
        }
        catch (Exception ex)
        {
            first ??= ex;
        }

        if (first is not null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(first).Throw();
    }

    private static void DeleteEmptyTestFolder(string name) => TaskSchedulerFolder.WithService(service =>
    {
        var root = TaskSchedulerFolder.Call(service, "GetFolder", @"\");
        try
        {
            TaskSchedulerFolder.Call(root, "DeleteFolder", name, 0);
        }
        catch (Exception ex) when (ex.HResult is unchecked((int)0x80070002) or unchecked((int)0x80070003))
        {
        }
        finally
        {
            TaskSchedulerFolder.Release(root);
        }
        return true;
    });
}
