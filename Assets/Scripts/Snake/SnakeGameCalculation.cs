using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class SnakeGameCalculation : MonoBehaviour
{
    private float timer = 0;
    private float tickRate = 0.5f;

    private FieldSquare[,] playingField;
    private List<SnakeBody> snake;
    private FieldSquare squareBehind;

    private SnakeDirection nextMoveDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        this.SpawnSnake();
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
    }

    private void GameTick()
    {
        this.TryMoveShape(this.snake.ToArray(), this.nextMoveDirection);
    }

    private bool TryMoveShape(SnakeBody[] currentBlocks, SnakeDirection direction)
    {
        int directionX;
        int directionY;

        switch (direction)
        {
            case SnakeDirection.Left:
                directionX = 1;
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



        for (int idx = 0; idx < currentBlocks.Count(); idx++)
        {
            SnakeBody block = currentBlocks.Reverse().ElementAt(idx);

            if (currentBlocks[0] == block)
            {
                int newX = block.PositionX + directionX;
                int newY = block.PositionY + directionY;

                if (newX < 0 || newX >= this.playingField.GetLength(0) || newY < 0 || newY >= this.playingField.GetLength(1))
                    return false;

                FieldSquare? destination = this.playingField[newX, newY];

                if (destination != null)
                    return false;
                 
                block.Move(this.nextMoveDirection);
            }
            else
            {
                SnakeBody nextBlock = currentBlocks.Reverse().ElementAt(idx + 1);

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
        return true;
    }

    private void SpawnSnake()
    {
        foreach(SnakeBody oldBody in this.snake)
        {
            if(oldBody.Visual != null)
                Destroy(oldBody.Visual);
        }

        this.snake?.Clear();

        this.snake.Add(new(4, 4));
        this.snake.Add(new(5, 4));

        foreach(SnakeBody body in this.snake)
        {
            this.playingField[body.PositionX, body.PositionY] = body;
        }
    }
}
