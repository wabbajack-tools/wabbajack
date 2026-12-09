#nullable enable
using System;
using System.IO;
using Wabbajack.DTOs;
using Wabbajack.Installer.Preflight.Rules;
using Wabbajack.Installer.Test.Preflight.Fakes;
using Wabbajack.Paths;
using Xunit;

namespace Wabbajack.Installer.Test.Preflight;

/// <summary>
///     Games whose main executable carries no version resource can opt in to using their Steam build ID as
///     the game version (<see cref="GameMetaData.UseSteamBuildIdAsVersion" />). Games that don't opt in keep
///     reading the executable, so their indexed versions (for example 0.0.0.0) are unchanged.
/// </summary>
public class GameVersionDetectorTests : IDisposable
{
    private readonly PreflightTestFolder _folder = new();
    private readonly FakeGameLocator _locator = new();

    public void Dispose()
    {
        _folder.Dispose();
    }

    /// <summary>A game folder whose main executable exists but has no version resource.</summary>
    private AbsolutePath GameFolderWithUnversionedExe(Game game)
    {
        var folder = _folder.NewFolder(game.ToString());
        var exe = folder.Combine(game.MetaData().MainExecutable!.Value);
        Directory.CreateDirectory(exe.Parent.ToString());
        File.WriteAllText(exe.ToString(), "no version resource");
        return folder;
    }

    [Fact]
    public void AnOptedInGameUsesItsSteamBuildId()
    {
        var folder = GameFolderWithUnversionedExe(Game.DaysGone);
        _locator.SteamBuildIds[Game.DaysGone] = "19221447";

        Assert.Equal("19221447", GameVersionDetector.Detect(Game.DaysGone, folder, _locator));
    }

    [Fact]
    public void AnOptedInGameWithoutASteamBuildIdHasNoVersion()
    {
        var folder = GameFolderWithUnversionedExe(Game.DaysGone);

        Assert.Null(GameVersionDetector.Detect(Game.DaysGone, folder, _locator));
    }

    [Fact]
    public void AGameThatDoesNotOptInIgnoresTheSteamBuildId()
    {
        var folder = GameFolderWithUnversionedExe(Game.SkyrimSpecialEdition);
        _locator.SteamBuildIds[Game.SkyrimSpecialEdition] = "12345678";

        Assert.Null(GameVersionDetector.Detect(Game.SkyrimSpecialEdition, folder, _locator));
    }

    [Fact]
    public void DaysGoneOptsIn()
    {
        Assert.True(Game.DaysGone.MetaData().UseSteamBuildIdAsVersion);
        Assert.False(Game.SkyrimSpecialEdition.MetaData().UseSteamBuildIdAsVersion);
    }
}
