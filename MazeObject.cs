using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="MazeObject", menuName="ScriptableObjects/MazeObject")]
public class MazeObject : ScriptableObject
{
    public int CellLengthCount;
    public int CellWidthCount;
    public float WallWidth;
    public float WallHeightOffset;
    public float RoofHeightOffset;
    public float WallRemovalProbability;

    public GameObject WallPrefab;
    public GameObject RoofTile;

    [HideInInspector]
    public bool IsMazeGenerated = false;

    //Accessible by maze solver algos
    [HideInInspector]
    public bool[,] S_Walls;
    
    [HideInInspector]
    public bool[,] E_Walls;

    [HideInInspector]
    public bool[,] OutOfBoundsArray;
}
