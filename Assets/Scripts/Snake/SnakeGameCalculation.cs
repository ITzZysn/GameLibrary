using Assets.Scripts.Snake;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SnakeGameCalculation : MonoBehaviour
{
    public GameObject Square;
    public GameObject AppleVisual;

    private float BlockLength;
    private float timer = 0;
    private float tickRate = 0.5f;
    private bool isProcessingInput = false;

    private FieldSquare[,] playingField = new FieldSquare[10, 20];
    private List<SnakeBody> snake;
    private FieldSquare squareBehind;
    private Apple apple;

    private Vector3 BoardStartPosition = new(-1.8f, 3.5f, 0f);

    private SnakeDirection nextMoveDirection = SnakeDirection.Right;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        this.BlockLength = this.Square.transform.localScale.x;

        this.SpawnSnake();
        this.AppleGeneration(this.BoardStartPosition);

        InputCollector.Instance.ActionReceivedInput += this.ProcessInput;
    }

    // Update is called once per frame
    private void Update()
    {
        this.timer += Time.deltaTime;

        if (this.timer >= this.tickRate)
        {
            this.timer -= this.tickRate;
            this.GameTick();
        }

        this.UpdateVisuals();
    }

    private void GameTick()
    {
        if (this.TryMoveSnake(this.snake.ToArray(), this.nextMoveDirection))
            this.UpdatePlayingField();

    }

    private void UpdatePlayingField()
    {
        for (int x = 0; x < this.playingField.GetLength(0); x++)
        {
            for (int y = 0; y < this.playingField.GetLength(1); y++)
            {
                this.playingField[x, y] = null;
            }
        }

        foreach (SnakeBody block in this.snake)
        {
            this.playingField[block.PositionX, block.PositionY] = block;
        }

        this.playingField[this.apple.PositionX, this.apple.PositionY] = this.apple;
    }

    private void UpdateVisuals()
    {
        foreach (SnakeBody block in this.snake)
        {
            Vector3 target = this.BoardStartPosition + new Vector3(
                block.PositionX * this.BlockLength,
                -block.PositionY * this.BlockLength,
                -1f
            );

            block.Visual.transform.position = Vector3.MoveTowards(
                block.Visual.transform.position,
                target,
                this.BlockLength / this.tickRate * Time.deltaTime
            );
        }
    }

    private bool TryMoveSnake(SnakeBody[] currentSnake, SnakeDirection direction)
    {
        int directionX;
        int directionY;

        switch (direction)
        {
            case SnakeDirection.Left:
                directionX = -1;
                directionY = 0;
                break;
            case SnakeDirection.Right:
                directionX = 1;
                directionY = 0;
                break;
            case SnakeDirection.Up:
                directionX = 0;
                directionY = -1;
                break;
            case SnakeDirection.Down:
                directionX = 0;
                directionY = 1;
                break;
            default: return false;
        }

        for (int idx = 0; idx < currentSnake.Count(); idx++)
        {
            SnakeBody block = currentSnake.Reverse().ElementAt(idx);

            if (currentSnake[0] == block)
            {
                int newX = block.PositionX + directionX;
                int newY = block.PositionY + directionY;

                if (newX < 0 || newX >= this.playingField.GetLength(0) || newY < 0 || newY >= this.playingField.GetLength(1))
                    return false;

                FieldSquare? destination = this.playingField[newX, newY];

                if (destination != null && destination is not Apple)
                    return false;

                block.Move(this.nextMoveDirection);

                if (destination is Apple)
                {
                    Destroy(this.apple.Visual);
                    this.apple = null;

                    this.AppleGeneration(this.BoardStartPosition);
                }
            }
            else
            {
                SnakeBody nextBlock = currentSnake.Reverse().ElementAt(idx + 1);

                if (block.PositionX == nextBlock.PositionX)
                {
                    if (block.PositionY > nextBlock.PositionY)
                        block.Move(SnakeDirection.Up);

                    else if (block.PositionY < nextBlock.PositionY)
                        block.Move(SnakeDirection.Down);

                    else
                        return false;
                }
                else
                {
                    if (block.PositionX > nextBlock.PositionX)
                        block.Move(SnakeDirection.Left);

                    else if (block.PositionX < nextBlock.PositionX)
                        block.Move(SnakeDirection.Right);

                    else
                        return false;
                }
            }
        }
        this.isProcessingInput = false;
        return true;
    }

    private void SpawnSnake()
    {
        if(this.snake != null)
            foreach (SnakeBody oldBody in this.snake)
            {
                if (oldBody.Visual != null)
                    Destroy(oldBody.Visual);
            }
        else
        {
            this.snake = new List<SnakeBody>();
        }

        this.snake?.Clear();

        this.snake.Add(new(6, 4));
        this.snake.Add(new(5, 4));
        this.snake.Add(new(4, 4));
        this.snake.Add(new(3, 4));


        foreach (SnakeBody body in this.snake)
        {
            this.playingField[body.PositionX, body.PositionY] = body;
        }

        this.NewSquares(this.snake.ToArray(), this.BoardStartPosition);
    }

    private void ProcessInput(Vector2 delta)
    {
        if (this.isProcessingInput)
            return;
       
        float x = Mathf.Abs(delta.x);
        float y = Mathf.Abs(delta.y);

        if (x > y)
        {
            if (delta.x < 0)
            {
                if (this.nextMoveDirection != SnakeDirection.Right && this.nextMoveDirection != SnakeDirection.Left)
                {
                    this.nextMoveDirection = SnakeDirection.Left;
                    this.isProcessingInput = true;
                }
                    
            }
            else
            {
                if (this.nextMoveDirection != SnakeDirection.Right && this.nextMoveDirection != SnakeDirection.Left)
                {
                    this.nextMoveDirection = SnakeDirection.Right;
                    this.isProcessingInput = true;
                }
            }
        }
        else
        {
            if (delta.y > 0)
            {
                if (this.nextMoveDirection != SnakeDirection.Up && this.nextMoveDirection != SnakeDirection.Down)
                {
                    this.nextMoveDirection = SnakeDirection.Up;
                    this.isProcessingInput = true;
                }
            }
            else
            {
                if (this.nextMoveDirection != SnakeDirection.Down && this.nextMoveDirection != SnakeDirection.Up)
                {
                    this.nextMoveDirection = SnakeDirection.Down;
                    this.isProcessingInput = true;
                }
            }
        }      
    }

    //private void MoveVisualSnake(SnakeBody[] currentSnake, SnakeDirection direction)
    //{
    //    for (int idx = 0; idx < currentSnake.Count(); idx++)
    //    {
    //        SnakeBody block = currentSnake.Reverse().ElementAt(idx);

    //        if (currentSnake[0] == block)
    //        {

    //            switch (direction)
    //            {
    //                case SnakeDirection.Left:
    //                    this.MoveVisualSnakeHead((int)MoveDirection.HorizontalMoveDirection.Left, (int)MoveDirection.VerticalMoveDirection.Dont, block);
    //                    break;
    //                case SnakeDirection.Right:
    //                    this.MoveVisualSnakeHead((int)MoveDirection.HorizontalMoveDirection.Right, (int)MoveDirection.VerticalMoveDirection.Dont, block);
    //                    break;
    //                case SnakeDirection.Up:
    //                    this.MoveVisualSnakeHead((int)MoveDirection.HorizontalMoveDirection.Dont, (int)MoveDirection.VerticalMoveDirection.Up, block);
    //                    break;
    //                case SnakeDirection.Down:
    //                    this.MoveVisualSnakeHead((int)MoveDirection.HorizontalMoveDirection.Dont, (int)MoveDirection.VerticalMoveDirection.Down, block);
    //                    break;
    //                default: return;
    //            }

    //        }
    //        else
    //        {
    //            GameObject nextVisualBlock = currentSnake.Reverse().ElementAt(idx + 1).Visual;

    //            float duration = 0.25f;
    //            float speed = Vector3.Distance(block.Visual.transform.position, nextVisualBlock.transform.position) / duration;

    //            block.Visual.transform.position = Vector3.MoveTowards(block.Visual.transform.position, nextVisualBlock.transform.position, speed * Time.deltaTime);
    //        }
    //    }
    //}

    //private void MoveVisualSnakeHead(int horizontalDirection, int verticalDirection, SnakeBody head)
    //{
    //    if (head == null)
    //        return;

    //    if (horizontalDirection == 0)
    //    {
    //        float distance = this.BlockLength * -verticalDirection;

    //        if (head.Visual == null)
    //            return;

    //        float targetY = this.BoardStartPosition.y - head.PositionY * this.BlockLength;
    //        float newY = head.Visual.transform.position.y + distance;

    //        if (verticalDirection == 1)
    //            head.Visual.transform.position = 
    //                new Vector3(
    //                    head.Visual.transform.position.x,
    //                    Mathf.Max(newY, targetY),
    //                    head.Visual.transform.position.z
    //                );

    //        else if( verticalDirection == -1)
    //            head.Visual.transform.position =
    //                new Vector3(
    //                    head.Visual.transform.position.x,
    //                    Mathf.Min(newY, targetY),
    //                    head.Visual.transform.position.z
    //                );
    //    }

    //    else if (verticalDirection == 0)
    //    {
    //        float distance = this.BlockLength * horizontalDirection;


    //        if (head.Visual == null)
    //            return;

    //        float targetX = this.BoardStartPosition.x + head.PositionX * Math.Abs(distance);
    //        float newX = head.Visual.transform.position.x + distance;

    //        if (horizontalDirection == 1)
    //            head.Visual.transform.position =
    //                    new Vector3(
    //                        Mathf.Max(newX, targetX),
    //                        head.Visual.transform.position.y,
    //                        head.Visual.transform.position.z
    //                    );

    //        else if (horizontalDirection == -1)
    //            head.Visual.transform.position =
    //                new Vector3(
    //                    Mathf.Min(newX, targetX),
    //                    head.Visual.transform.position.y,
    //                    head.Visual.transform.position.z
    //                );
            
    //    }
    //}

    private void NewSquares(SnakeBody[] currentShape, Vector3 startPosition)
    {
        List<GameObject> visualBlocksList = new List<GameObject>();

        foreach (SnakeBody block in currentShape)
        {
            Vector3 VisualPlacementPosition = startPosition + new Vector3(block.PositionX * this.BlockLength, block.PositionY * -this.BlockLength, -1f);

            GameObject CurrentVisualBlock = Instantiate(this.Square, VisualPlacementPosition, Quaternion.identity);

            CurrentVisualBlock.transform.SetParent(this.transform);

            block.Visual = CurrentVisualBlock;
        }
    }

    private void AppleGeneration(Vector3 startPosition)
    {
        List<Vector2Int> emptySpaces = new List<Vector2Int>();

        for (int x = 0; x < this.playingField.GetLength(0); x++)
        {
            for (int y = 0; y < this.playingField.GetLength(1); y++)
            {
                if (this.playingField[x, y] == null)
                {
                    emptySpaces.Add(new Vector2Int(x, y));
                }
            }
        }

        System.Random random = new System.Random();

        Vector2Int choosenSpace = emptySpaces[random.Next(0, emptySpaces.Count)];

        this.apple = new Apple(choosenSpace.x, choosenSpace.y, this.AppleVisual);
        this.playingField[choosenSpace.x, choosenSpace.y] = this.apple;

        Vector3 VisualPlacementPosition = startPosition + new Vector3(this.apple.PositionX * this.BlockLength, this.apple.PositionY * -this.BlockLength, -1f);

        this.apple.Visual = Instantiate(this.apple.Visual, VisualPlacementPosition, Quaternion.identity);
    }
}
