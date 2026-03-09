using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class MazeGenerator : MonoBehaviour
{
    public int width = 21;
    public int height = 21;

    public GameObject wallPrefab;
    public GameObject floorPrefab;
    public Transform player;   
    public TMP_Text debugText; // Inspectorで割り当て

    int[,] maze;

    void Start()
    {
        //    debugText.text = "GenerateMaze：Player Pos: " + transform.position.ToString();
        GenerateMaze();

        //    debugText.text = "BuildMaze：Player Pos: " + transform.position.ToString();
        BuildMaze();

        //    debugText.text = "PlacePlayer：Player Pos: " + transform.position.ToString();
        PlacePlayer();
        //  player.transform.position = FindCenter();
    }

    public void GenerateMaze()
    {
        maze = new int[width, height];

        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
            maze[x, y] = 1;

        Dig(1, 1);
    }

    void Dig(int x, int y)
    {
        maze[x, y] = 0;

        int[] dirs = {0,1,2,3};
        Shuffle(dirs);

        foreach (int dir in dirs)
        {
            int dx = 0;
            int dy = 0;

            if (dir == 0) dy = 1;
            if (dir == 1) dy = -1;
            if (dir == 2) dx = 1;
            if (dir == 3) dx = -1;

            int nx = x + dx * 2;
            int ny = y + dy * 2;

            if (nx > 0 && nx < width-1 && ny > 0 && ny < height-1)
            {
                if (maze[nx,ny] == 1)
                {
                    maze[x + dx, y + dy] = 0;
                    Dig(nx, ny);
                }
            }
        }
    }

    void Shuffle(int[] array)
    {
        for (int i = array.Length -1; i >0; i--)
        {
            int r = Random.Range(0, i+1);
            int tmp = array[i];
            array[i] = array[r];
            array[r] = tmp;
        }
    }

    void BuildMaze()
    {
        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            if (maze[x,y] == 1)
            {
                Instantiate(wallPrefab, new Vector3(x,1,y), Quaternion.identity);
            }
            else
            {
                Instantiate(floorPrefab, new Vector3(x,0,y), Quaternion.identity);
            }
        }
    }
    Vector3 FindCenter()
    {
        int cx = width / 2;
        int cy = height / 2;

        for(int r = 0; r < width; r++)
        {
            for(int dx = -r; dx <= r; dx++)
            {
                for(int dy = -r; dy <= r; dy++)
                {
                    int x = cx + dx;
                    int y = cy + dy;

                    if(maze[x,y] == 0)
                    {
                        return new Vector3(x,1,y);
                    }
                }
            }
        }

        return Vector3.zero;
    }   

    void PlacePlayer()
    {
        int cx = width / 2;
        int cy = height / 2;

        for(int r = 0; r < Mathf.Max(width, height); r++)
        {
            for(int dx = -r; dx <= r; dx++)
            {
                for(int dy = -r; dy <= r; dy++)
                {
                    int x = cx + dx;
                    int y = cy + dy;

                    if (x >= 0 && x < width && y >= 0 && y < height && maze[x,y] == 0)
                    {
                        player.transform.position = new Vector3(x, 1, y);
                        return;
                    }
                }
            }
        }
    }

}

