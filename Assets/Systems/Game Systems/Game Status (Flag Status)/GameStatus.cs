public class GameStatus 
{
    public static bool isDialogueOpen = false;
    public static bool isInventoryOpen = false;
    public static bool isMapOpen = false;
    public static bool isQuestPaperOpen = false;


    public static bool GameIsLoadScene = false;

    public static bool UIMenuIsOpen = false; 

    public static bool UIEndGameIsOpen = false;

    public static bool hasBlueKey = false;

    public static bool InMainMenu = false;
    public static bool returnMenu = false;

    public static bool isHasMeetFisher = false;


    public static bool PlayerCanMove()
    {
        if (!isDialogueOpen && !isInventoryOpen 
            && !UIMenuIsOpen && !UIEndGameIsOpen) 
        { 
                return true;
        }
        return false;
    }

    // status of puzzle staute
    public static bool isFinishPuzzleStatue = false;
    public static bool isOpenChest = false;

    // status of puzzle bell
    public static bool isBeginPuzzleBell = false;
    public static bool isFinishPuzzleBell = false;
    public static bool isOpenChest_PuzzleBell = false;
    public static bool isPlayingPattern = false;
    public static bool isPressButton = false;

    // status of Miner 
    public static bool firstOpenChestMiner = false;
    public static bool isMainGateOpen = false;

    // status of hide and seek
    public static bool isPlayingHASGlobal = false;

    // Map changes
    public static bool hasYellowKey = false;
    public static bool hasMeetGoblin = false;

    //tutorial status
    public static bool isOpenTutorial = false;

    // Reset Status 
    public static void ResetGameStatus()
    {
        isDialogueOpen = false;
        isInventoryOpen = false;
        UIMenuIsOpen = false;
        UIEndGameIsOpen = false;
        isMainGateOpen = false;
        isMapOpen = false;
        isQuestPaperOpen = false;

        isFinishPuzzleStatue = false;
        isOpenChest = false;

        isBeginPuzzleBell = false;
        isFinishPuzzleBell = false;
        isOpenChest_PuzzleBell = false;
        isPlayingPattern = false;
        isPressButton = false;

        firstOpenChestMiner = false;

        returnMenu = false;
        hasBlueKey = false;
        firstOpenChestMiner= false;

        hasYellowKey = false;
        hasMeetGoblin = false;

        isHasMeetFisher = false;

        isOpenTutorial = false;
        isPlayingHASGlobal = false;
    }
}
