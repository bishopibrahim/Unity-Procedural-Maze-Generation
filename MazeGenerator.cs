using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class MazeGenerator : MonoBehaviour
{

    public MazeObject MazeParameters;

    private bool[,] S_Walls;
    private bool[,] E_Walls;
    private bool[,] OutOfBoundsArray;
    private bool[,] VisitationArray;
    private bool[,] InQueue;
    
    private int LatticeWidth;
    private int LatticeLength;
    private int LatticeSize;
    private int TotalNumberOfTilesToVisit = 0;
    private int NumberOfTilesThatHaveBeenVisited = 0;
    InputHandler Inputhandler;

    bool MazeInstantiated = false;
    bool MazeReady = false;
    bool MazeWasReady = false;

    private List<Tuple<int,int>> RandomStartingTileQueue;
    private List<Tuple<int,int>> TileQueue;
    private List<Tuple<int,int>> DebugQueue;

    System.Random Rand;

    void Start() //EXHIBITS INTENDED FUNCTIONALITY
    {
        Rand = new System.Random();
        LatticeWidth = MazeParameters.CellWidthCount; //Pads the edges of the maze
        LatticeLength = MazeParameters.CellLengthCount;
        LatticeSize = LatticeWidth*LatticeLength;

        //Constructors
        S_Walls = new bool[LatticeWidth, LatticeLength];
        E_Walls = new bool[LatticeWidth, LatticeLength];
        InQueue = new bool[LatticeWidth, LatticeLength];

        OutOfBoundsArray = new bool[LatticeWidth, LatticeLength];
        VisitationArray = new bool[LatticeWidth, LatticeLength];

        RandomStartingTileQueue = new List<Tuple<int,int>>();
        TileQueue = new List<Tuple<int,int>>();
        DebugQueue = new List<Tuple<int,int>>();

        Inputhandler = GetComponent<InputHandler>();
        Initialize();
        
    }

    void Update()
    {
        if (TileQueue.Count == 0)
        {
            MazeReady = true;
        }
        if (TileQueue.Count > 0)
        {
            RecursiveBacktracker();
        }
        else if ((MazeInstantiated != true) && (MazeReady))
        {
            GenerateMaze();
            MazeInstantiated = true;
        }

        MazeWasReady = MazeReady;
    }

    void Initialize()
    {
        for (int x=0; x<LatticeWidth; x++)
        {
            for (int y=0;y<LatticeLength; y++)
            {
                
                VisitationArray[x,y] = false;
                InQueue[x,y] = false;
                if (OutOfBoundsArray[x,y] == false)
                {
                    S_Walls[x,y] = true; 
                    E_Walls[x,y] = true;
                    
                    TotalNumberOfTilesToVisit += 1;
                    RandomStartingTileQueue.Add(new Tuple<int,int>(x,y)); //DEFINITELY WORKS
                }
            }
        }

        RandomStartingTileQueue.DurstenfeldShuffle(); //DEFINITELY WORKS
        TileQueue.Add(RandomStartingTileQueue.Pop(0)); //DEFINITELY WORKS
        InQueue[TileQueue[0].Item1, TileQueue[0].Item2] = true;
        NumberOfTilesThatHaveBeenVisited += 1;
    }

    void RecursiveBacktracker()
    {
        Tuple<int,int> CurrentCell = TileQueue[0];
        Tuple<int,int> NextCell = RandomNextStep(CurrentCell);

        if (NextCell == null) //Dead end
        {
            Tuple<int,int> SolidCell = CurrentCell;
            VisitationArray[SolidCell.Item1, SolidCell.Item2] = true;
            TileQueue.Pop(0);

            
            if (TileQueue.Count > 0)
            {
                InQueue[SolidCell.Item1, SolidCell.Item2] = false;
                
                ClearWall(SolidCell, TileQueue[0]); //HIGHLY SUSPECT
            }
            
        }
        else //Not a dead end, add new cell to queue
        {
            NumberOfTilesThatHaveBeenVisited += 1;
            InQueue[NextCell.Item1, NextCell.Item2] = true;
            TileQueue.Insert(0, NextCell);
        }
        
    }

    Tuple<int,int> RandomNextStep(Tuple<int,int> CurrentTile)
    {
        List<int> PossibleDirectionList = new List<int>();
        for (int i=0; i<4; i++)
        {
            if (OutOfBounds(Step(CurrentTile, i)) == false)
            {
                PossibleDirectionList.Add(i);
            }
        }
        if (PossibleDirectionList.Count == 0)
        {
            return null;
        }
        else
        {
            int RandomDirectionChoice = Rand.Next(0, PossibleDirectionList.Count);
            return Step(CurrentTile, PossibleDirectionList[RandomDirectionChoice]);
        }
        
    }

    bool OutOfBounds(Tuple<int,int> Tile)
    {
        if (Tile.Item1 < 0 || Tile.Item1 >= LatticeWidth || Tile.Item2 < 0 || Tile.Item2 >= LatticeLength) // Array bounds check
        {
            return true;
        }
        if (OutOfBoundsArray[Tile.Item1, Tile.Item2] == true) // Modifiable OOB check
        {
            return true;
        }
        if (VisitationArray[Tile.Item1, Tile.Item2] == true)
        {
            return true;
        }
        if (InQueue[Tile.Item1, Tile.Item2] == true)
        {
            return true;
        }
        
        return false;
        
    }

    bool WallGenOutOfBounds(Tuple<int,int> Tile)
    {
        if (Tile.Item1 < 0 || Tile.Item1 >= LatticeWidth || Tile.Item2 < 0 || Tile.Item2 >= LatticeLength) // Array bounds check
        {
            return true;
        }
        if (OutOfBoundsArray[Tile.Item1, Tile.Item2] == true) // Modifiable OOB check
        {
            return true;
        }
        
        return false;
        
    }

    Tuple<int,int> Step(Tuple<int,int> Tile, int direction)
    {
        switch (direction)
        {
            case 0: // North
                return new Tuple<int,int>(Tile.Item1, Tile.Item2 - 1);
                break;
            case 1: // East
                return new Tuple<int,int>(Tile.Item1 + 1, Tile.Item2);
                break;
            case 2: // South
                return new Tuple<int,int>(Tile.Item1, Tile.Item2 + 1);
                break;
            case 3: // West
                return new Tuple<int,int>(Tile.Item1 - 1, Tile.Item2);
                break;
            default:
                return null;
                break;
        }
    }

    void ClearWall(Tuple<int,int> Tile1, Tuple<int,int> Tile2)
    {
        if (Tile1.Item2 == Tile2.Item2 - 1)  //Tile1 is below Tile2
        {
            S_Walls[Tile2.Item1, Tile2.Item2] = false;
        }
        else if (Tile1.Item2 == Tile2.Item2 + 1)  //Tile1 is above Tile2
        {
            S_Walls[Tile1.Item1, Tile1.Item2] = false;
        }
        else if (Tile1.Item1 == Tile2.Item1 + 1) //Tile1 is to the right of Tile2
        {
            E_Walls[Tile2.Item1, Tile2.Item2] = false;
        }
        else if (Tile1.Item1 == Tile2.Item1 - 1) //Tile1 is to the left of Tile2
        {
            E_Walls[Tile1.Item1, Tile1.Item2] = false;
        }
    }

    void GenerateMaze()
    {
        for (int x=0; x<LatticeWidth; x++)
        {
            for (int y=0; y<LatticeLength; y++)
            {
                float WallInstantiationRandomVariable = (float)Rand.NextDouble();
                
                if (S_Walls[x,y])
                {
                    if ((WallInstantiationRandomVariable >= MazeParameters.WallRemovalProbability) || (WallGenOutOfBounds(new Tuple<int,int>(x,y-1)) == true))
                    { 
                        InstantiateWall(x,y,2);
                    }
                    else 
                    {
                        S_Walls[x,y] = false;
                    }
                }

                if (E_Walls[x,y])
                {
                    if ((WallInstantiationRandomVariable >= MazeParameters.WallRemovalProbability) || (WallGenOutOfBounds(new Tuple<int,int>(x+1,y)) == true))
                    { 
                        InstantiateWall(x,y,1);
                    }
                    else
                    {
                        E_Walls[x,y] = false;
                    }
                }
                //Generate outer wall
                if (x==0)
                {
                    InstantiateWall(x,y,3);
                }

                if (y==LatticeLength-1)
                {
                    InstantiateWall(x,y,0);
                } 
                
            }
        }
        //Build ceiling
        GameObject RoofTile = Instantiate(MazeParameters.RoofTile, new Vector3(0.5f*MazeParameters.WallWidth*MazeParameters.CellWidthCount, MazeParameters.RoofHeightOffset, 0.5f*MazeParameters.WallWidth*MazeParameters.CellWidthCount), new Quaternion(), GetComponent<Transform>());
        Transform RoofTransform = RoofTile.GetComponent<Transform>();
        Vector3 CeilingScale = new Vector3(RoofTransform.localScale.x * LatticeWidth, 1.0f, RoofTransform.localScale.z * LatticeWidth);
        RoofTransform.localScale = CeilingScale;

        //RoofTile Mat scaling
        MeshRenderer meshrenderer = RoofTile.GetComponentInChildren<MeshRenderer>();
        Vector2 currentScale = meshrenderer.material.mainTextureScale;
        meshrenderer.material.mainTextureScale = currentScale * LatticeLength;

        MazeParameters.IsMazeGenerated = true;
        WriteMazeObjectVariables();
    } 

    void InstantiateWall(int x, int y, int direction)
    {
        float RealWidth = MazeParameters.WallWidth * MazeParameters.CellWidthCount;
        float RealLength = MazeParameters.WallWidth * MazeParameters.CellLengthCount;
        float IndividualCellWidth = MazeParameters.WallWidth;
        float IndividualCellLength = MazeParameters.WallWidth; 
        
        Vector3 position = new Vector3((x+0.5f) * IndividualCellWidth, 0, 1.0f * (y+0.5f) * IndividualCellLength);
        Quaternion rotation = new Quaternion();

        if (direction == 1 || direction == 3)
        {
            rotation = Quaternion.AngleAxis(90, Vector3.up);
        }

        switch (direction)
        {
            case 0:
                position = position + 0.5f * IndividualCellLength * Vector3.forward;
                break;
            case 1:
                position = position + 0.5f * IndividualCellLength * Vector3.right;
                break;
            case 2:
                position = position + -0.5f * IndividualCellLength * Vector3.forward;
                break;
            case 3:
                position = position + -0.5f * IndividualCellLength * Vector3.right;
                break;
            case 5:
                rotation = Quaternion.AngleAxis(45, Vector3.up);
                break;
            default:
                break;
        }

        position = position + MazeParameters.WallHeightOffset*Vector3.up;
        Instantiate(MazeParameters.WallPrefab, position, rotation, GetComponent<Transform>());
    }

    void WriteMazeObjectVariables()
    {
        MazeParameters.S_Walls = S_Walls;
        MazeParameters.E_Walls = E_Walls;
        MazeParameters.OutOfBoundsArray = OutOfBoundsArray;
    }
}