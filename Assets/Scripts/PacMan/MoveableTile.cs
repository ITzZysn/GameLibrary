using System;
using System.Collections;
using UnityEngine;

public class MoveableTile: Tile
{
    public HorizontalMoveDirection currentHorizontalMoveDirection { get; private set; } = HorizontalMoveDirection.Dont;
    public VerticalMoveDirection currentVerticalMoveDirection { get; private set; } = VerticalMoveDirection.Dont;

    public Action CollisionAction;
    public Action MoveAction;

    private float moveRate = 100000000000000000;
    private float timer = 0;

    private void Update()
    {
        this.timer += Time.deltaTime;

        if(this.timer >= this.moveRate)
        {
            this.timer -= this.moveRate;
            this.MoveAction?.Invoke();
        }
    }

    public void Initialize(Vector2Int matrixposition, Vector2 boardStartPosition, float blockLength, float moveRate)
    {
        base.Initialize(matrixposition, boardStartPosition, blockLength);
        StartCoroutine( this.MoveVisual(moveRate));

        this.moveRate = moveRate;
    }

    public Vector2Int MoveTile(HorizontalMoveDirection horizontalMoveDirection, VerticalMoveDirection verticalMoveDirection)
    {
        this.matrixPosition += new Vector2Int((int) horizontalMoveDirection, (int) verticalMoveDirection);

        this.currentHorizontalMoveDirection = horizontalMoveDirection;
        this.currentVerticalMoveDirection = verticalMoveDirection;

        if(horizontalMoveDirection == HorizontalMoveDirection.Dont)
        {
            if(verticalMoveDirection == VerticalMoveDirection.Up)
            {
                this.transform.Rotate(0f, 0f, 90f);
            }
            else
            {
                this.transform.Rotate(0f, 0f, -90f);
            }
        }
        else
        {
            if(horizontalMoveDirection == HorizontalMoveDirection.Left)
            {
                this.transform.Rotate(0f, 0f, 180f);
            }
            else
            {
                this.transform.Rotate(0f, 0f, 0f);
            }
        }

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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        this.CollisionAction.Invoke();
    }
}
