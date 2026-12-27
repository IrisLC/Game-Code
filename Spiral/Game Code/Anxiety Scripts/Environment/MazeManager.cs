using UnityEngine;

public class MazeManager : MonoBehaviour
{
    /// <summary>
    /// Ends the maze with a call to the gameManager
    /// </summary>
    /// <param name="Succeeded">if the player made it to the goal</param>
    public static void FinishLevel(bool Succeeded)
    {


        ServiceLocator<GameManager>.GetService().SucceededMaze = Succeeded;
        GameManager.LoadLevelType(GameManager.LevelTypes.Office);
    }
}
