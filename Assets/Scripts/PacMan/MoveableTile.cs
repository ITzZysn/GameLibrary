using System.Collections;
using UnityEngine;

public class MoveableTile: Tile
{
    public override void Initialize(Vector2Int matrixposition, Vector2 boardStartPosition, float blockLength)
    {
        base.Initialize(matrixposition, boardStartPosition, blockLength);
        StartCoroutine( this.MoveVisual(0.2f));
    }

    public Vector2Int MoveTile(HorizontalMoveDirection horizontalMoveDirection, VerticalMoveDirection verticalMoveDirection)
    {
        this.matrixPosition += new Vector2Int((int) horizontalMoveDirection, (int) verticalMoveDirection);

        return this.matrixPosition;
    }

    private IEnumerator MoveVisual(float duration)
    {
        while (true)
        {
            Vector2 target = this.boardStartPosition + new Vector2(
                this.matrixPosition.x * this.blockLength,
                -this.matrixPosition.y * this.blockLength
            );

            this.transform.position = Vector3.MoveTowards(
                this.transform.position,
                target,
                this.blockLength / duration * Time.deltaTime
            );

            yield return null;
        }
        
    }
}
