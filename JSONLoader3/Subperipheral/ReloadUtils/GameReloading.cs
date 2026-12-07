using DiskCardGame;

namespace JSONLoader3.Subperipheral.ReloadUtils;

/// <summary>
/// The class is an assortment of Helpers related to reloading the game.
/// </summary>
public class GameReloading
{
    /// <summary>
    /// Reloads the Game.
    /// </summary>
    public static void ReloadGame()
    {
        if (SaveManager.SaveFile == null)
            return;

        if (SaveFile.IsAscension)
            ReloadKaycees();
        else if (SaveManager.SaveFile.IsPart1)
            ReloadPart1();
        else if  (SaveManager.SaveFile.IsPart2)
            ReloadPart2();
        else if  (SaveManager.SaveFile.IsPart3)
            ReloadPart3();
        else if  (SaveManager.SaveFile.IsGrimora)
            ReloadGrimora();
        else if  (SaveManager.SaveFile.IsMagnificus)
            ReloadMagnificus();
    }

    /// <summary>
    /// Reloads the Game from the Menu.
    /// </summary>
    public static void ReloadFromMenu()
    {
        FrameLoopManager.Instance.SetIterationDisabled(false);
        MenuController.ReturnToStartScreen();
        MenuController.LoadGameFromMenu(false);
    }
    
    /// <summary>
    /// Reloads the Game from Part 1
    /// </summary>
    public static void ReloadPart1()
    {
        ReloadFromMenu();
    }

    /// <summary>
    /// Reloads the Game from Part 2
    /// </summary>
    public static void ReloadPart2()
    {
        ReloadFromMenu();
    }

    /// <summary>
    /// Reloads the Game from Part 3
    /// </summary>
    public static void ReloadPart3()
    {
        ReloadFromMenu();
    }

    /// <summary>
    /// Reloads the Game from Grimora's Section.
    /// </summary>
    public static void ReloadGrimora()
    {
        ReloadFromMenu();
    }

    /// <summary>
    /// Reloads the Game from Magnificus's Section.
    /// </summary>
    public static void ReloadMagnificus()
    {
        ReloadFromMenu();
    }

    /// <summary>
    /// Reloads the Game from Kaycee's Mod.
    /// </summary>
    public static void ReloadKaycees()
    {
        FrameLoopManager.Instance.SetIterationDisabled(false);
        SceneLoader.Load("Ascension_Configure");
        FrameLoopManager.Instance.SetIterationDisabled(false);
        SaveManager.savingDisabled = false;
        MenuController.LoadGameFromMenu(false);
    }
}