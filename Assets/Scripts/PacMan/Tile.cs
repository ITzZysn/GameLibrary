using UnityEngine;

public class Tile: MonoBehaviour
{
    public Vector2Int matrixPosition {  get; protected set; }
    protected Vector2 boardStartPosition;

    protected float blockLength;

    public TileID ID;
    protected bool isInitialized;

    public virtual void Initialize(Vector2Int matrixposition, Vector2 boardStartPosition, float blockLength)
    {
        if (this.isInitialized)
            return;

        this.matrixPosition = matrixposition;
        this.blockLength = blockLength;
        this.boardStartPosition = boardStartPosition;

        this.transform.position = (Vector2) this.matrixPosition * this.blockLength;

        this.InitializeVisual();

        this.isInitialized = true;
    }

    protected void InitializeVisual()
    {
        this.transform.position = this.boardStartPosition + new Vector2(
                this.matrixPosition.x * this.blockLength,
                -this.matrixPosition.y * this.blockLength
            );
    }
}
