using System;
using Unity.VisualScripting;
using UnityEngine;

public class PacmanCalculation : MonoBehaviour
{
    private Vector2 boardStartPosition = new(-1.8f, 3.5f);

    private float timer = 0f;
    private float tickRate = 0.2f;

    private bool isProcessingInput;

    private HorizontalMoveDirection currentHorizontalMoveDirection = HorizontalMoveDirection.Right;
    private VerticalMoveDirection currentVerticalMoveDirection = VerticalMoveDirection.Dont;

    private HorizontalMoveDirection nextHorizontalMoveDirection = HorizontalMoveDirection.Dont;
    private VerticalMoveDirection nextVerticalMoveDirection = VerticalMoveDirection.Dont;

    private MoveableTile pacmanScript;

    private PacMapGeneration pacmanMapGeneration; 

    private Tile[,] matrix = new Tile[10, 20];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Debug.Log("START");

        this.pacmanMapGeneration = this.AddComponent<PacMapGeneration>();

        Vector2Int[] pacmanPosition;

        (this.matrix, pacmanPosition) = this.pacmanMapGeneration.CreateMap(this.boardStartPosition, 0.4f);

        Debug.Log("MAP CREATED");

        this.matrix[pacmanPosition.x, pacmanPosition.y].TryGetComponent(out this.pacmanScript);

        Debug.Log("PACMAN FOUND");
    }

    // Update is called once per frame
    void Update()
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

            this.matrix[currentPosition.x, currentPosition.y] = null;

            Vector2Int newPosition = this.pacmanScript.MoveTile(this.currentHorizontalMoveDirection, this.currentVerticalMoveDirection);

            this.matrix[newPosition.x, newPosition.y] = this.pacmanScript;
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
            this.matrix[currentPosition.x, currentPosition.y] = null;

            Vector2Int newPosition = this.pacmanScript.MoveTile(this.currentHorizontalMoveDirection, this.currentVerticalMoveDirection);

            this.matrix[newPosition.x, newPosition.y] = this.pacmanScript;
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

    private void GhostCalculation()
    {

    }
}
