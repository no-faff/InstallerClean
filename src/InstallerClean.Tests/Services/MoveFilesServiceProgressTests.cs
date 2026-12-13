using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using InstallerClean.Models;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services;

/// <summary>
/// What a Move and a Delete report as they go: the bytes of a Move that copies, partway
/// through each file as well as between files, and files only for a Move by rename and
/// for a Delete.
/// </summary>
public class MoveFilesServiceProgressTests
{
    private const string Dir = @"C:\Windows\Installer";
    private const string SameDrive = @"C:\ic-test-backup";
    private const string OtherDrive = @"D:\ic-test-backup";
    private const int Megabyte = 1 << 20;
    private static readonly string A = $@"{Dir}\a.msi";
    private static readonly string B = $@"{Dir}\b.msi";
    private static readonly string C = $@"{Dir}\c.msi";

    private static readonly long SizeA = Megabyte * 5 / 2;
    private const long SizeB = 100;
    private static readonly long SizeC = Megabyte;
    private static readonly long Everything = SizeA + SizeB + SizeC;

    private readonly MockFileSystem _fs = new();
    private readonly ScriptedInHandFolder _hand;
    private readonly ScriptedSignals _signals = new();
    private readonly ScriptedBatchCheck _checks = new();
    private readonly FakeRecordsWatch _watch = new();
    private readonly List<OperationProgress> _reports = [];

    public MoveFilesServiceProgressTests()
    {
        _fs.AddFile(A, new MockFileData(new byte[SizeA]));
        _fs.AddFile(B, new MockFileData(new byte[SizeB]));
        _fs.AddFile(C, new MockFileData(new byte[SizeC]));
        _hand = new ScriptedInHandFolder(_fs);
    }

    private Task<MoveResult> Move(
        string destination, TimeSpan every, bool read = true, IReadOnlyList<string>? files = null,
        CancellationToken token = default, Action<OperationProgress>? onReport = null)
    {
        var batch = files ?? [A, B, C];
        return new MoveFilesService(_fs, _signals, _checks, _hand, null, installerFolderOverride: null)
        {
            DiscardWaits = [],
            CopyReportInterval = every,
        }.MoveFilesAsync(
            StandingChecks.Of(batch, _watch, baseline: read ? StandingChecks.ReadingOf(_fs, batch) : null),
            destination,
            new SyncProgress<OperationProgress>(p =>
            {
                _reports.Add(p);
                onReport?.Invoke(p);
            }),
            cancellationToken: token);
    }

    private static void AssertNeverBackwardsAndInside(IEnumerable<OperationProgress> reports)
    {
        // The share of the batch, since a check that drops a file takes its bytes out of the
        // total and a report's bytes done can fall with it.
        var last = 0.0;
        foreach (var report in reports.Where(r => r.BytesTotal >= 0))
        {
            Assert.True(report.BytesDone <= report.BytesTotal, $"{report.BytesDone} past {report.BytesTotal}");
            var share = (double)report.BytesDone / report.BytesTotal;
            Assert.True(share >= last - 1e-9, $"went back from {last} to {share}");
            last = share;
        }
    }

    [Fact]
    public async Task A_move_by_copy_reports_the_bytes_done_partway_through_each_file()
    {
        var result = await Move(OtherDrive, TimeSpan.Zero);

        Assert.Equal(3, result.MovedCount);
        Assert.All(_reports, r => Assert.Equal(Everything, r.BytesTotal));
        AssertNeverBackwardsAndInside(_reports);

        // a.msi: reached at nothing done, then after each of its three reads, the last one byte
        // short of the file's end until the file is finished with.
        var inA = _reports.Where(r => r.CurrentFile == 1).Select(r => r.BytesDone).ToList();
        Assert.Equal([0L, Megabyte, 2L * Megabyte, SizeA - 1], inA);

        // No report made partway through a file puts the batch at its end, the last file's included.
        Assert.All(_reports.Where(r => r.Resumed), r => Assert.True(r.BytesDone < r.BytesTotal));

        // b.msi is reached with a.msi counted whole.
        Assert.Equal(SizeA, _reports.First(r => r.CurrentFile == 2).BytesDone);
        Assert.Equal(SizeA + SizeB, _reports.First(r => r.CurrentFile == 3).BytesDone);
    }

    [Fact]
    public async Task A_report_made_partway_through_a_file_is_not_one_of_a_file_newly_reached()
    {
        await Move(OtherDrive, TimeSpan.Zero);

        // Three files reached, so three reports a host counts as files. Every other one is
        // marked as the file already reached, which a host prints and announces nothing for.
        Assert.Equal(3, _reports.Count(r => !r.Resumed));
        var file = 0;
        foreach (var report in _reports)
        {
            if (!report.Resumed) file = report.CurrentFile;
            else Assert.Equal(file, report.CurrentFile);
        }
    }

    [Fact]
    public async Task A_report_is_made_at_most_once_in_the_interval()
    {
        await Move(OtherDrive, TimeSpan.FromHours(1));

        Assert.Equal(3, _reports.Count);
        Assert.All(_reports, r => Assert.False(r.Resumed));
        AssertNeverBackwardsAndInside(_reports);
    }

    [Fact]
    public async Task A_move_by_rename_is_reported_in_files_only()
    {
        var result = await Move(SameDrive, TimeSpan.Zero);

        Assert.Equal(3, result.MovedCount);
        Assert.Equal(3, _reports.Count);
        Assert.All(_reports, r =>
        {
            Assert.Equal(-1, r.BytesDone);
            Assert.Equal(-1, r.BytesTotal);
        });
    }

    [Fact]
    public async Task A_delete_is_reported_in_files_only()
    {
        var reports = new List<OperationProgress>();
        var result = await new DeleteFilesService(_fs, _signals, _checks, _hand, installerFolderOverride: null)
            .DeleteFilesAsync(
                StandingChecks.Of([A, B, C], _watch, baseline: StandingChecks.ReadingOf(_fs, [A, B, C])),
                new SyncProgress<OperationProgress>(reports.Add));

        Assert.Equal(3, result.DeletedCount);
        Assert.Equal(3, reports.Count);
        Assert.All(reports, r =>
        {
            Assert.Equal(-1, r.BytesDone);
            Assert.Equal(-1, r.BytesTotal);
        });
    }

    [Fact]
    public async Task A_check_that_read_the_size_of_no_file_leaves_a_move_by_copy_reported_in_files()
    {
        var result = await Move(OtherDrive, TimeSpan.Zero, read: false);

        Assert.Equal(3, result.MovedCount);
        Assert.Equal(3, _reports.Count);
        Assert.All(_reports, r => Assert.Equal(-1, r.BytesTotal));
    }

    [Fact]
    public async Task A_copy_made_again_does_not_move_the_figure_back()
    {
        var changed = false;
        _hand.OnStep = (step, path) =>
        {
            if (step != "hold" || changed) return;
            changed = true;
            _fs.File.WriteAllBytes(path, new byte[SizeA]);
            _fs.File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddMinutes(1));
        };

        var result = await Move(OtherDrive, TimeSpan.Zero, files: [A]);

        Assert.Equal(1, result.MovedCount);
        Assert.Equal(2, _hand.Steps.Count(step => step == "copy-open a.msi"));
        AssertNeverBackwardsAndInside(_reports);
        Assert.Equal(SizeA - 1, _reports.Max(r => r.BytesDone));
    }

    [Fact]
    public async Task Files_a_later_check_drops_lower_the_total_without_taking_the_share_back_or_past_the_end()
    {
        _watch.OnRead = (watch, n) =>
        {
            if (n == 2) watch.Reading = RecordsWatchReading.Changed;
        };
        _checks.ThenStands(A);

        var result = await Move(OtherDrive, TimeSpan.Zero);

        Assert.Equal([A], result.HeldBack);
        AssertNeverBackwardsAndInside(_reports);
        var last = _reports.Last(r => r.BytesTotal >= 0);
        Assert.Equal(SizeB + SizeC, last.BytesTotal);
        Assert.True(last.BytesDone < last.BytesTotal, "files are still to go, so the batch is not at its end");
    }

    [Fact]
    public async Task A_cancel_made_in_a_report_partway_through_a_file_stops_the_copy_and_leaves_the_file()
    {
        using var cancel = new CancellationTokenSource();
        var partway = 0;

        var result = await Move(
            OtherDrive, TimeSpan.Zero, files: [A], token: cancel.Token,
            onReport: p =>
            {
                if (p.Resumed && ++partway == 2) cancel.Cancel();
            });

        Assert.True(result.Cancelled);
        Assert.Equal(0, result.MovedCount);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.File.Exists(_fs.Path.Combine(OtherDrive, "a.msi")));
        Assert.Equal(2, partway);
    }

    [Fact]
    public async Task A_host_that_throws_in_a_report_partway_through_a_file_costs_the_file_nothing()
    {
        var result = await Move(
            OtherDrive, TimeSpan.Zero, files: [A], onReport: p =>
            {
                if (p.Resumed) throw new InvalidOperationException("host");
            });

        Assert.Equal(1, result.MovedCount);
        Assert.Empty(result.Errors);
    }
}
