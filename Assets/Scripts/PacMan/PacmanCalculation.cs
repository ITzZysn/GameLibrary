using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class PacmanCalculation : MonoBehaviour
{
    public GameObject PauseMenu;
    public Sprite FrightenedGhostSprite;
    public GameObject ScoreObject;
    

    private Vector2 boardStartPosition = new(-1.9f, 1.9f);

    private float timer = 0f;
    private float tickRate = 6f;
    private int ghostEatingMultiplier = 0;

    private bool isProcessingInput;
    private bool isPowerPelletMode;

    private HorizontalMoveDirection currentHorizontalMoveDirection = HorizontalMoveDirection.Right;
    private VerticalMoveDirection currentVerticalMoveDirection = VerticalMoveDirection.Dont;

    private HorizontalMoveDirection nextHorizontalMoveDirection = HorizontalMoveDirection.Dont;
    private VerticalMoveDirection nextVerticalMoveDirection = VerticalMoveDirection.Dont;

    private MoveableTile pacmanScript;
    private MoveableTile redGhostScript;
    private MoveableTile blueGhostScript;
    private MoveableTile orangeGhostScript;
    private MoveableTile pinkGhostScript;

    private MoveableTile[] ghostScripts = new MoveableTile[4];
    private Sprite[] ghostSprites = new Sprite[4];

    private PacMapGeneration pacmanMapGeneration; 

    private Tile[,] matrix = new Tile[20, 20];

    private ScoreHandler scoreHandler;


    private void Start()
    {
        Debug.Log("START");

        InputCollector.Instance.ActionReceivedInputDelta2 += this.ProcessInput;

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
                    this.redGhostScript.MoveAction += redGhostMovement;
                    this.ghostScripts[0] = moveableTile;
                    this.ghostSprites[0] = moveableTile.GetComponent<SpriteRenderer>().sprite;
                    break;
                case TileID.blueghost:
                    this.blueGhostScript = moveableTile;
                    this.blueGhostScript.MoveAction += blueGhostMovement;
                    this.ghostScripts[1] = moveableTile;
                    this.ghostSprites[1] = moveableTile.GetComponent<SpriteRenderer>().sprite;
                    break;
                case TileID.orangeghost:
                    this.orangeGhostScript = moveableTile;
                    this.orangeGhostScript.MoveAction += orangeGhostMovement;
                    this.ghostScripts[2] = moveableTile;
                    this.ghostSprites[2] = moveableTile.GetComponent<SpriteRenderer>().sprite;
                    break;
                case TileID.pinkghost:
                    this.pinkGhostScript = moveableTile;
                    this.pinkGhostScript.MoveAction += pinkGhostMovement;
                    this.ghostScripts[3] = moveableTile;
                    this.ghostSprites[3] = moveableTile.GetComponent<SpriteRenderer>().sprite;
                    break;
            }
        }

        this.pacmanScript.CollisionAction += this.CollisionHandler;
        this.pacmanScript.MoveAction += this.PacmanMovementHandler;

        this.scoreHandler = new ScoreHandler(this.ScoreObject, this.PauseMenu.transform.Find("TotalScoreText").gameObject, this.PauseMenu.transform.Find("HighScoreText").gameObject);
    }

    private void Update()
    {
        if(this.isPowerPelletMode)
        {
            this.timer += Time.deltaTime;

            if (this.timer >= this.tickRate) 
            {
                this.timer -= this.tickRate;

                this.ghostEatingMultiplier = 0;

                for (int i = 0; i < this.ghostScripts.Length; i++)
                {
                    if (this.ghostScripts[i] == null)
                        continue;
                    this.ghostScripts[i].gameObject.GetComponent<SpriteRenderer>().sprite = this.ghostSprites[i];
                }

                this.isPowerPelletMode = false;
            }
        }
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

    private Vector2Int[] CalculateGhostMovementPossibilities(MoveableTile ghostScript)
    {
        List<Vector2Int> possiblePositions = new List<Vector2Int>();

        Vector2Int possiblePosition;
        
       
        for (int i = 0; i < 4; i++ )
        {
            possiblePosition = ghostScript.matrixPosition;

            switch (i)
            {
                case 0:
                    possiblePosition.y++;
                break;

                case 1:
                    possiblePosition.x++;
                break;

                case 2:
                    possiblePosition.y--;
                break;

                case 3:
                    possiblePosition.x--;
                break;
            }

            if (this.matrix[possiblePosition.x, possiblePosition.y]?.ID != TileID.wall)
            {
                possiblePositions.Add(possiblePosition);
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

        Debug.Log($"GHOST STUCK at {currentPosition}");
        return currentPosition;     
    }

    private void CollisionHandler(Collider2D collider)
    {
        if (!this.isPowerPelletMode)
        {
            Time.timeScale = 0.0f;

            this.PauseMenu.SetActive(true);
        }
        else
        {
            this.scoreHandler.UpdateScore(200 * 2 ^ this.ghostEatingMultiplier);

            this.ghostEatingMultiplier++;

            MoveableTile collidedGhostScript = collider.gameObject.GetComponent<MoveableTile>();

            collidedGhostScript.Respawn();
        }
    }

    private void RestartGame()
    {

    }

    private void PacmanMovementHandler()
    {
        Vector2Int currentPosition = this.pacmanScript.matrixPosition;

        if
        (
            (this.nextHorizontalMoveDirection != HorizontalMoveDirection.Dont || this.nextVerticalMoveDirection != VerticalMoveDirection.Dont) &&

            this.matrix[currentPosition.x + (int)this.nextHorizontalMoveDirection, currentPosition.y + (int)this.nextVerticalMoveDirection]?.ID != TileID.wall &&
            this.matrix[currentPosition.x + (int)this.nextHorizontalMoveDirection, currentPosition.y + (int)this.nextVerticalMoveDirection]?.ID != TileID.ghostwall
        )
        {
            this.currentHorizontalMoveDirection = this.nextHorizontalMoveDirection;
            this.currentVerticalMoveDirection = this.nextVerticalMoveDirection;

            this.nextHorizontalMoveDirection = HorizontalMoveDirection.Dont;
            this.nextVerticalMoveDirection = VerticalMoveDirection.Dont;

            currentPosition = this.pacmanScript.MoveTile(this.currentHorizontalMoveDirection, this.currentVerticalMoveDirection);
        }
        else if
        (
            this.matrix[currentPosition.x + (int)this.currentHorizontalMoveDirection, currentPosition.y + (int)this.currentVerticalMoveDirection]?.ID != TileID.wall &&
            this.matrix[currentPosition.x + (int)this.currentHorizontalMoveDirection, currentPosition.y + (int)this.currentVerticalMoveDirection]?.ID != TileID.ghostwall
        )
        {
            currentPosition = this.pacmanScript.MoveTile(this.currentHorizontalMoveDirection, this.currentVerticalMoveDirection);
        }

        if (this.matrix[currentPosition.x, currentPosition.y]?.ID == TileID.Pellet)
        {
            Destroy(this.matrix[currentPosition.x, currentPosition.y]?.gameObject);
            this.matrix[currentPosition.x, currentPosition.y] = null;

            this.scoreHandler.UpdateScore(10);
        }
        else if (this.matrix[currentPosition.x, currentPosition.y]?.ID == TileID.PowerPellet)
        {
            Destroy(this.matrix[currentPosition.x, currentPosition.y]?.gameObject);
            this.matrix[currentPosition.x, currentPosition.y] = null;

            this.PowerPelletModeStarter();
            this.scoreHandler.UpdateScore(50);
        }
    }

    private void PowerPelletModeStarter()
    {
        this.isPowerPelletMode = true;

        foreach(MoveableTile ghostScript in this.ghostScripts)
        {
            ghostScript.GetComponent<SpriteRenderer>().sprite = this.FrightenedGhostSprite;
        }
    }

    private void redGhostMovement()
    {
        Vector2Int MovePosition = this.CalculateBestGhostMovementOption(this.CalculateGhostMovementPossibilities(this.redGhostScript), this.pacmanScript.matrixPosition, this.redGhostScript.matrixPosition);
        Vector2Int DistanceVector = MovePosition - this.redGhostScript.matrixPosition;
        this.redGhostScript.MoveTile((HorizontalMoveDirection)Mathf.Clamp(DistanceVector.x, -1, 1), (VerticalMoveDirection)Mathf.Clamp(DistanceVector.y, -1, 1));
    }

    private void pinkGhostMovement()
    {
        Vector2Int MovePosition = this.CalculateBestGhostMovementOption(this.CalculateGhostMovementPossibilities(this.pinkGhostScript), this.pacmanScript.matrixPosition +
            new Vector2Int((int)this.pacmanScript.currentHorizontalMoveDirection * 4, (int)this.pacmanScript.currentVerticalMoveDirection * 4), this.pinkGhostScript.matrixPosition);
        Vector2Int DistanceVector = MovePosition - this.pinkGhostScript.matrixPosition;
        this.pinkGhostScript.MoveTile((HorizontalMoveDirection)Mathf.Clamp(DistanceVector.x, -1, 1), (VerticalMoveDirection)Mathf.Clamp(DistanceVector.y, -1, 1));
    }

    private void orangeGhostMovement()
    {
        Vector2Int MovePosition;

        MovePosition = this.CalculateBestGhostMovementOption(this.CalculateGhostMovementPossibilities(this.orangeGhostScript), this.redGhostScript.matrixPosition + (this.pacmanScript.matrixPosition - redGhostScript.matrixPosition) / 2, this.orangeGhostScript.matrixPosition);
        Vector2Int DistanceVector = MovePosition - this.orangeGhostScript.matrixPosition;
        this.orangeGhostScript.MoveTile((HorizontalMoveDirection)Mathf.Clamp(DistanceVector.x, -1, 1), (VerticalMoveDirection)Mathf.Clamp(DistanceVector.y, -1, 1));
    }
    private void blueGhostMovement()
    {
        Vector2Int MovePosition = this.CalculateBestGhostMovementOption(this.CalculateGhostMovementPossibilities(this.blueGhostScript), this.pacmanScript.matrixPosition, this.blueGhostScript.matrixPosition);
        Vector2Int DistanceVector = MovePosition - this.blueGhostScript.matrixPosition;
        this.blueGhostScript.MoveTile((HorizontalMoveDirection)Mathf.Clamp(DistanceVector.x, -1, 1), (VerticalMoveDirection)Mathf.Clamp(DistanceVector.y, -1, 1));
    }
}
