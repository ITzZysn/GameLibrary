using System;
using System.Collections;
using UnityEngine;

public class MoveableTile: Tile
{
    public HorizontalMoveDirection currentHorizontalMoveDirection { get; private set; } = HorizontalMoveDirection.Dont;
    public VerticalMoveDirection currentVerticalMoveDirection { get; private set; } = VerticalMoveDirection.Dont;

    public Action<Collider2D> CollisionAction;
    public Action MoveAction;

    private Vector2Int StartPositionMatrix;

    private float tickRate = 100000000000000000;
    private float moveRate = 100000000000000000;
    private float RespawnTime = 6;

    private float timer = 0;
    private bool isRespawning = false;

    private void Update()
    {
        if (!this.isRespawning)
        {
            this.timer += Time.deltaTime;

            if (this.timer >= this.tickRate)
            {
                this.timer -= this.moveRate;
                this.MoveAction?.Invoke();
            }
        }
        else
        {
            this.timer += Time.deltaTime;

            if (this.timer >= this.tickRate)
            {
                this.timer -= this.tickRate;

                this.isRespawning = false;
                this.tickRate = this.moveRate;

                this.gameObject.GetComponent<Collider2D>().enabled = true;
            }
        }
    }

    public void Initialize(Vector2Int matrixposition, Vector2 boardStartPosition, float blockLength, float moveRate)
    {
        if (this.isInitialized)
            return;

        base.Initialize(matrixposition, boardStartPosition, blockLength);

        this.StartPositionMatrix = matrixposition;

        this.moveRate = moveRate;
        this.tickRate = this.moveRate;

        StartCoroutine(this.MoveVisual());
    }

    public Vector2Int MoveTile(HorizontalMoveDirection horizontalMoveDirection, VerticalMoveDirection verticalMoveDirection)
    {
        this.matrixPosition += new Vector2Int((int) horizontalMoveDirection, (int) verticalMoveDirection);

        this.currentHorizontalMoveDirection = horizontalMoveDirection;
        this.currentVerticalMoveDirection = verticalMoveDirection;

        if(this.ID == TileID.pacman)
        {
            if (horizontalMoveDirection == HorizontalMoveDirection.Dont)
            {
                if (verticalMoveDirection == VerticalMoveDirection.Up)
                {
                    this.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                }
                else if (verticalMoveDirection == VerticalMoveDirection.Down)
                {
                    this.transform.rotation = Quaternion.Euler(0f, 0f, -90f);
                }
            }
            else
            {
                if (horizontalMoveDirection == HorizontalMoveDirection.Left)
                {
                    this.transform.rotation = Quaternion.Euler(0f, 0f, 180f);
                }
                else if (horizontalMoveDirection == HorizontalMoveDirection.Right)
                {
                    this.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                }
            }
        }        

        return this.matrixPosition;
    }

    private IEnumerator MoveVisual()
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
                this.blockLength / this.moveRate * Time.deltaTime
            );

            yield return null;
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        this.CollisionAction?.Invoke(collision);
    }

    public void Respawn()
    {
        this.isRespawning = true;

        this.matrixPosition = this.StartPositionMatrix;

        this.tickRate = this.RespawnTime;
        this.timer = 0f;

        this.gameObject.GetComponent<Collider2D>().enabled = false; 
    }
}
