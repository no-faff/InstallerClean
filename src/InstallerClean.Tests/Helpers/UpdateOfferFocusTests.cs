using InstallerClean.Helpers;

namespace InstallerClean.Tests.Helpers;

/// <summary>Which of the update card's steps takes focus.</summary>
public class UpdateOfferFocusTests
{
    private static List<string> Tried(bool unprompted, string? takesFocus)
    {
        var tried = new List<string>();
        Func<bool> Step(string name) => () =>
        {
            tried.Add(name);
            return name == takesFocus;
        };

        UpdateOfferFocus.ToFirstStep(unprompted,
            Step("UpdateNow"), Step("ScoopCopy"), Step("Link"), Step("NetFrameworkLink"), Step("Continue"));
        return tried;
    }

    [Theory]
    [InlineData("UpdateNow", "UpdateNow")]
    [InlineData("ScoopCopy", "UpdateNow,ScoopCopy")]
    [InlineData("Link", "UpdateNow,ScoopCopy,Link")]
    [InlineData("NetFrameworkLink", "UpdateNow,ScoopCopy,Link,NetFrameworkLink")]
    [InlineData(null, "UpdateNow,ScoopCopy,Link,NetFrameworkLink,Continue")]
    public void A_card_the_person_opened_with_or_asked_for_takes_the_first_step_that_takes_focus(
        string? takesFocus, string tried)
        => Assert.Equal(tried.Split(','), Tried(unprompted: false, takesFocus));

    [Fact]
    public void An_unprompted_card_goes_to_Continue_without_updating_alone()
        => Assert.Equal(new[] { "Continue" }, Tried(unprompted: true, takesFocus: "UpdateNow"));
}
