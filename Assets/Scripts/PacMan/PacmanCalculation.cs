using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class PacmanCalculation : MonoBehaviour
{
    public GameObject PauseMenu;

    private Vector2 boardStartPosition = new(-1.9f, 1.9f);

    private float timer = 0f;
    private float tickRate = 0.2f;

    private bool isProcessingInput;

    private HorizontalMoveDirection currentHorizontalMoveDirection = HorizontalMoveDirection.Right;
    private VerticalMoveDirection currentVerticalMoveDirection = VerticalMoveDirection.Dont;

    private HorizontalMoveDirection nextHorizontalMoveDirection = HorizontalMoveDirection.Dont;
    private VerticalMoveDirection nextVerticalMoveDirection = VerticalMoveDirection.Dont;

    private MoveableTile pacmanScript;
    private MoveableTile redGhostScript;
    private MoveableTile blueGhostScript;
    private MoveableTile orangeGhostScript;
    private MoveableTile pinkGhostScript;

    private PacMapGeneration pacmanMapGeneration; 

    private Tile[,] matrix = new Tile[20, 20];

    private void Start()
    {
        Debug.Log("START");

        this.pacmanMapGeneration = this.AddComponent<PacMapGeneration>();

        MoveableTile[] moveableTiles;

        (this.matrix, moveableTiles) = this.pacmanMapGeneration.CreateMap(this.boardStartPosition, 0.2f);

        Debug.Log("MAP CREATED");

        foreach(MoveableTile moveableTile in moveableTiles)
        {
            switch (moveableTile.ID)
            {
                case TileID.pacman:
                    this.pacmanScript = moveableTile;
                    break;
                case TileID.redghost:
                    this.redGhostScript = moveableTile;
                    break;
                case TileID.blueghost:
                    this.blueGhostScript = moveableTile;
                    break;
                case TileID.orangeghost:
                    this.orangeGhostScript = moveableTile;
                    break;
                case TileID.pinkghost:
                    this.pinkGhostScript = moveableTile;
                    break;
            }
        }
    }

    private void Update()
    {
        this.timer += Time.deltaTime;

        if (this.timer >= this.tickRate)
        {
            this.timer -= this.tickRate;
            this.GameTick();
        }

        InputCollector.Instance.ActionReceivedInputDelta2 += this.ProcessInput;
    }

    private void GameTick()
    {
        Vector2Int currentPosition = this.pacmanScript.matrixPosition;

        if
        (
            currentPosition.x + (int)this.nextHorizontalMoveDirection < this.matrix.GetLength(0) &&
            currentPosition.y + (int)this.nextVerticalMoveDirection < this.matrix.GetLength(1) &&

            (this.nextHorizontalMoveDirection != HorizontalMoveDirection.Dont || this.nextVerticalMoveDirection != VerticalMoveDirection.Dont) &&

            currentPosition.x + (int)this.nextHorizontalMoveDirection >= 0 &&
            currentPosition.y + (int)this.nextVerticalMoveDirection >= 0 &&

            this.matrix[currentPosition.x + (int)this.nextHorizontalMoveDirection, currentPosition.y + (int)this.nextVerticalMoveDirection]?.ID != TileID.wall &&
            this.matrix[currentPosition.x + (int)this.nextHorizontalMoveDirection, currentPosition.y + (int)this.nextVerticalMoveDirection]?.ID != TileID.ghostwall
        )
        {
            this.currentHorizontalMoveDirection = this.nextHorizontalMoveDirection;
            this.currentVerticalMoveDirection = this.nextVerticalMoveDirection;

            this.nextHorizontalMoveDirection = HorizontalMoveDirection.Dont;
            this.nextVerticalMoveDirection = VerticalMoveDirection.Dont;

            Vector2Int newPosition = this.pacmanScript.MoveTile(this.currentHorizontalMoveDirection, this.currentVerticalMoveDirection);
        }
        else if 
        (
            currentPosition.x + (int)this.currentHorizontalMoveDirection < this.matrix.GetLength(0) &&
            currentPosition.y + (int)this.currentVerticalMoveDirection < this.matrix.GetLength(1) &&

            currentPosition.x + (int)this.currentHorizontalMoveDirection >= 0 &&
            currentPosition.y + (int)this.currentVerticalMoveDirection >= 0 &&

            this.matrix[currentPosition.x + (int)this.currentHorizontalMoveDirection, currentPosition.y + (int)this.currentVerticalMoveDirection]?.ID != TileID.wall &&
            this.matrix[currentPosition.x + (int)this.currentHorizontalMoveDirection, currentPosition.y + (int)this.currentVerticalMoveDirection]?.ID != TileID.ghostwall
        )
        {
            Vector2Int newPosition = this.pacmanScript.MoveTile(this.currentHorizontalMoveDirection, this.currentVerticalMoveDirection);
        }

        this.GhostHandler();
    }

    private void ProcessInput(Vector2 delta)
    {
        if (this.isProcessingInput)
            return;

        this.isProcessingInput = true;

        float x = Mathf.Abs(delta.x);
        float y = Mathf.Abs(delta.y);

        if (x > y)
        {
            if (delta.x < 0)
            {
                this.nextHorizontalMoveDirection = HorizontalMoveDirection.Left;
                this.nextVerticalMoveDirection = VerticalMoveDirection.Dont;
            }
            else
            {
                this.nextHorizontalMoveDirection = HorizontalMoveDirection.Right;
                this.nextVerticalMoveDirection = VerticalMoveDirection.Dont;
            }
        }
        else
        {
            if (delta.y > 0)
            {
                this.nextHorizontalMoveDirection = HorizontalMoveDirection.Dont;
                this.nextVerticalMoveDirection = VerticalMoveDirection.Up;
            }
            else
            {
                this.nextHorizontalMoveDirection = HorizontalMoveDirection.Dont;
                this.nextVerticalMoveDirection = VerticalMoveDirection.Down;
            }
        }

        this.isProcessingInput = false;
    }

    private void GhostHandler()
    {
        Vector2Int MovePosition = Vector2Int.zero;
        MovePosition = this.CalculateBestGhostMovementOption( this.CalculateGhostMovementPossibilities(this.redGhostScript), this.pacmanScript.matrixPosition, this.redGhostScript.matrixPosition);

        Vector2Int DistanceVector = MovePosition - this.redGhostScript.matrixPosition;

        this.redGhostScript.MoveTile((HorizontalMoveDirection)Mathf.Clamp(DistanceVector.x, -1, 1), (VerticalMoveDirection)Mathf.Clamp(DistanceVector.y, -1, 1));

        MovePosition = this.CalculateBestGhostMovementOption(this.CalculateGhostMovementPossibilities(this.orangeGhostScript), this.redGhostScript.matrixPosition + (this.pacmanScript.matrixPosition - redGhostScript.matrixPosition) / 2, this.orangeGhostScript.matrixPosition);

        DistanceVector = MovePosition - this.orangeGhostScript.matrixPosition;

        this.orangeGhostScript.MoveTile((HorizontalMoveDirection)Mathf.Clamp(DistanceVector.x, -1, 1), (VerticalMoveDirection)Mathf.Clamp(DistanceVector.y, -1, 1));

        MovePosition = this.CalculateBestGhostMovementOption(this.CalculateGhostMovementPossibilities(this.pinkGhostScript), this.pacmanScript.matrixPosition +
            new Vector2Int((int) this.pacmanScript.currentHorizontalMoveDirection * 4, (int) this.pacmanScript.currentVerticalMoveDirection * 4) , this.pinkGhostScript.matrixPosition);

        DistanceVector = MovePosition - this.pinkGhostScript.matrixPosition;

        this.pinkGhostScript.MoveTile((HorizontalMoveDirection)Mathf.Clamp(DistanceVector.x, -1, 1), (VerticalMoveDirection)Mathf.Clamp(DistanceVector.y, -1, 1));

        MovePosition = this.CalculateBestGhostMovementOption(this.CalculateGhostMovementPossibilities(this.blueGhostScript), this.pacmanScript.matrixPosition, this.blueGhostScript.matrixPosition);

        DistanceVector = MovePosition - this.blueGhostScript.matrixPosition;

        this.blueGhostScript.MoveTile((HorizontalMoveDirection)Mathf.Clamp(DistanceVector.x, -1, 1), (VerticalMoveDirection)Mathf.Clamp(DistanceVector.y, -1, 1));
    }

    private Vector2Int[] CalculateGhostMovementPossibilities(MoveableTile ghostScript)
    {
        List<Vector2Int> possiblePositions = new List<Vector2Int>();

        Vector2Int possiblePosition;
        
       
        for (int i = 0; i < 4; i++ )
        {
            possiblePosition = Vector2Int.zero;

            switch (i)
            {
                case 0:
                    possiblePosition = ghostScript.matrixPosition;
                    possiblePosition.y++;

                    if (this.matrix[possiblePosition.x, possiblePosition.y] == null || this.matrix[possiblePosition.x, possiblePosition.y].ID == TileID.ghostwall)
                    {
                        possiblePositions.Add(possiblePosition);
                    }
                break;

                case 1:
                    possiblePosition = ghostScript.matrixPosition;
                    possiblePosition.x++;

                    if (this.matrix[possiblePosition.x, possiblePosition.y] == null || this.matrix[possiblePosition.x, possiblePosition.y].ID == TileID.ghostwall)
                    {
                        possiblePositions.Add(possiblePosition);
                    }
                break;

                case 2:
                    possiblePosition = ghostScript.matrixPosition;
                    possiblePosition.y--;

                    if (this.matrix[possiblePosition.x, possiblePosition.y] == null || this.matrix[possiblePosition.x, possiblePosition.y].ID == TileID.ghostwall)
                    {
                        possiblePositions.Add(possiblePosition);
                    }
                break;

                case 3:
                    possiblePosition = ghostScript.matrixPosition;
                    possiblePosition.x--;

                    if (this.matrix[possiblePosition.x, possiblePosition.y] == null || this.matrix[possiblePosition.x, possiblePosition.y].ID == TileID.ghostwall)
                    {
                        possiblePositions.Add(possiblePosition);
                    }
                break;
            }
        }

        if (ghostScript.currentVerticalMoveDirection != VerticalMoveDirection.Dont || ghostScript.currentHorizontalMoveDirection != HorizontalMoveDirection.Dont)
        {
            Vector2Int reversePosition = ghostScript.matrixPosition -
            new Vector2Int(
                (int)ghostScript.currentHorizontalMoveDirection,
                (int)ghostScript.currentVerticalMoveDirection
            );

            int index = possiblePositions.IndexOf(reversePosition);

            if (possiblePositions.Count > 1 && index != -1)
            {
                possiblePositions.RemoveAt(index);
            }
        }

        return possiblePositions.ToArray();
    }

    private Vector2Int CalculateBestGhostMovementOption(Vector2Int[] possiblePositions, Vector2Int ghostTargetPosition, Vector2Int currentPosition)
    {
        List<float> vectorsToTarget = new List<float> ();

        if(possiblePositions.Length != 0)
        {
            foreach (Vector2 position in possiblePositions)
            {
                vectorsToTarget.Add(Vector2.Distance(position, ghostTargetPosition));
            }

            float smallestDistance = vectorsToTarget.Min();

            return possiblePositions[vectorsToTarget.IndexOf(smallestDistance)];
        }

        return currentPosition;     
    }

    private void DeathHandler()
    {
        Time.timeScale = 0.0f;

        this.PauseMenu.SetActive(true);
    }

    private void RestartGame()
    {

    }
}
