using UnityEngine;

public class Tile: MonoBehaviour
{
    protected Vector2 matrixPosition;
    protected Vector2 visualPosition;
    protected float blockLength;

    public void Initialize(Vector2 matrixposition, float blockLength)
    {
        this.matrixPosition = matrixposition;
        this.blockLength = blockLength;

        this.visualPosition = this.matrixPosition * this.blockLength;
    }

}
