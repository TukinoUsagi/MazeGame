using UnityEngine;

public class GameManager : MonoBehaviour
{
    public MazeGenerator mazeGenerator;

    void Start()
    {
        Debug.Log("GameManager Start");
        mazeGenerator.GenerateMaze();
    }

    public void GameClear()
    {
        Debug.Log("GAME CLEAR!");
    }
}

