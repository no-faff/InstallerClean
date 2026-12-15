using InstallerClean.Helpers;

namespace InstallerClean.Tests.Helpers;

// How the main window's explanation (the first region) and the scan's result (the second)
// share the height of the page.
public class DetailWindowSizingResultsFirstTests
{
    [Theory]
    // Room for both: each takes what it asks for.
    [InlineData(900, 300, 200, 64, 300, 200)]
    // No bound at all, as the window measures its content to fit it.
    [InlineData(double.PositiveInfinity, 300, 200, 64, 300, 200)]
    // Short of room: the result is whole and the explanation gets the rest.
    [InlineData(350, 300, 200, 64, 150, 200)]
    // A result that leaves less than the floor: the explanation keeps the floor.
    [InlineData(250, 300, 220, 64, 64, 186)]
    // A result taller than the room: it scrolls above the explanation's floor.
    [InlineData(250, 300, 500, 64, 64, 186)]
    // An explanation shorter than the floor keeps only its own height.
    [InlineData(250, 40, 500, 64, 40, 210)]
    // A room under twice the floor: half each.
    [InlineData(100, 300, 500, 64, 50, 50)]
    // No floor element to read: the result may take the whole room.
    [InlineData(250, 300, 500, 0, 0, 250)]
    public void The_result_gets_its_height_first_and_the_explanation_keeps_its_floor(
        double room, double first, double second, double floor, double firstGets, double secondGets)
    {
        Assert.Equal((firstGets, secondGets), DetailWindowSizing.ResultsFirstHeights(room, first, second, floor));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(40)]
    [InlineData(300)]
    public void The_explanation_is_never_nothing_while_there_is_room(double room)
    {
        Assert.True(DetailWindowSizing.ResultsFirstHeights(room, 300, 500, 64).First > 0);
    }
}
