using UnityEngine;

public class SnakeBody: FieldSquare
{
    public SnakeBody(int positionX, int positionY, GameObject visual)
    {
        this.PositionX = positionX;
        this.PositionY = positionY;
        this.Visual = visual;
    }

    public void Move(SnakeDirection direction)
    {
        switch(direction)
        {
            case SnakeDirection.Left:
                this.PositionX--;
                break;
            case SnakeDirection.Right:
                this.PositionX++;
                break;
            case SnakeDirection.Up: 
                this.PositionY--;
                break;
            case SnakeDirection.Down:
                this.PositionY++;
                break;
        }
    }
}
