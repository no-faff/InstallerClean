namespace InstallerClean.Helpers;

/// <summary>Which of the update card's steps takes focus as the card goes up.</summary>
internal static class UpdateOfferFocus
{
    /// <summary>
    /// Tries the card's steps in turn until one takes focus: Update now, Copy beside
    /// Scoop's update command, the download link, the .NET Framework link, then Continue
    /// without updating. A card that came by itself (<paramref name="unprompted"/>) goes to
    /// Continue without updating alone. Do not give it any other step: a Space or Enter
    /// meant for what the person was doing behind it would start an update or open a page.
    /// Each argument focuses its own button and answers whether it took it.
    /// </summary>
    public static void ToFirstStep(bool unprompted, Func<bool> updateNow, Func<bool> scoopCopy,
        Func<bool> link, Func<bool> netFrameworkLink, Func<bool> continueWithout)
    {
        if (!unprompted && (updateNow() || scoopCopy() || link() || netFrameworkLink()))
            return;

        continueWithout();
    }
}
