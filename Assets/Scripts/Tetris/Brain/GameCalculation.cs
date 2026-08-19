using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameCalculation : MonoBehaviour
{
    #region public GameObjects

    [Header("GameObjects")]
    public GameObject Square;
    public GameObject ScoreObject;
    public GameObject LvlObject;

    #endregion

    #region private Variables

    [Header("UI Info")]
    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI lvlText;

    private float BlockLength;
    private Vector3 BoardStartPosition = new(-1.8f, 3.5f, 0f);


    [Header("Shapes")]
    private Block[] nextShape;
    private Block[] currentShape;
    private Block[,] Matrix = new Block[10, 20];


    [Header("Game Info")]
    private int level = 0;
    private int currentScore = 0;
    private int rowsClearedSum = 0;

    private bool isFalling = false;


    private List<int> fullRowIDs = new List<int>();

    private readonly SemaphoreSlim boardLock = new SemaphoreSlim(1, 1);// AI Code

    #region Input Variables
    [Header("Phone Input System")]

    private InputAction touchPressAction;
    private InputAction touchPositionAction;

    private Vector2 swipeStartPosition;
    private bool isSwiping;
    private bool swipeProcessed;

    private float minSwipeDistance = 50f;

    [Header("Keyboard Input System")]
    private float keyboardInitialDelay = 0.2f;
    private float keyboardRepeatDelay = 0.1f;

    private float keyboardHoldTime = 0f;
    private float nextKeyboardInputTime = 0f;

    private bool isProcessingInput;

    private InputAction keyboardAction;

    private Vector2 swipeDelta;
    private Vector2 keyDelta;

    #endregion Input Variables



    [Header("Animation of Full Rows")]

    private bool animateFullRow = false;
    private float fullRowAnimationTime = 0f;
    private float fullRowAnimationDuration = 1f;

    private List<int> rowsAnimating = new List<int>();

    #endregion private Variables

    #region private Unity Functions

    private void Awake()
    {
        this.OnDisable();

        this.ScoreObject.TryGetComponent(out this.scoreText);
        this.LvlObject.TryGetComponent(out this.lvlText);

        InputSystem_Actions inputActions = new InputSystem_Actions();

        this.touchPressAction = inputActions.Controls.TouchPress;
        this.touchPositionAction = inputActions.Controls.TouchPosition;
        this.keyboardAction = inputActions.Controls.KeyboardControl;

        this.touchPressAction?.Enable();
        this.touchPositionAction?.Enable();
        this.keyboardAction?.Enable();
    }

    private void OnEnable()
    {
        this.touchPressAction?.Enable();
        this.touchPositionAction?.Enable();
        this.keyboardAction?.Enable();
    }

    private void OnDisable()
    {
        this.touchPressAction?.Disable();
        this.touchPositionAction?.Disable();
        this.keyboardAction?.Disable();
    }

    public async void Start()
    {
        this.BlockLength = this.Square.transform.localScale.x;

        this.CreatePreview();
        this.TrySpawnBlock();

        this.isFalling = true;

        await this.GameTicksHandler();

    }

    private void Update()
    {
        if (this.isFalling)
            this.VisualShapeFall();

        this.DetectSwipe();
        this.DetectKeyStrokes();

        if (this.animateFullRow)
            this.AnimateFullRows();
    }

    #endregion

    #region private Input Functions

    private void DetectSwipe()
    {
        bool pressed = this.touchPressAction.IsPressed();
        Vector2 currentPosition = this.touchPositionAction.ReadValue<Vector2>();

        if (!pressed)
        {
            this.isSwiping = false;
            this.swipeProcessed = false;
            return;
        }

        if (!this.isSwiping)
        {
            this.isSwiping = true;
            this.swipeProcessed = false;
            this.swipeStartPosition = currentPosition;
            return;
        }

        if (this.swipeProcessed)
            return;

        Vector2 delta = currentPosition - this.swipeStartPosition;

        if (delta.magnitude < this.minSwipeDistance)
            return;

        this.swipeProcessed = true;

        this.ProcessSwipe(delta);
    }

    private void DetectKeyStrokes()
    {
        this.keyDelta = this.keyboardAction.ReadValue<Vector2>();

        if (this.keyDelta == Vector2.zero)
        {
            this.keyboardHoldTime = 0f;
            return;
        }

        if (this.keyboardHoldTime == 0f)
        {
            this.keyboardHoldTime = Time.time;

            this.ProcessSwipe(this.keyDelta);
            this.nextKeyboardInputTime = Time.time + this.keyboardInitialDelay;

            return;
        }

        if (Time.time < this.nextKeyboardInputTime)
            return;

        this.nextKeyboardInputTime = Time.time + this.keyboardRepeatDelay;

        this.ProcessSwipe(this.keyDelta);
    }

    private async void ProcessSwipe(Vector2 delta)
    {
        if (this.isProcessingInput)
            return;

        this.isProcessingInput = true;

        try
        {
            float x = Mathf.Abs(delta.x);
            float y = Mathf.Abs(delta.y);

            if (x > y)
            {
                if (delta.x < 0)
                {
                    if
                    (
                        await this.TryMoveShape
                        (
                            (int)MoveDirection.HorizontalMoveDirection.Left,
                            (int)MoveDirection.VerticalMoveDirection.Dont,
                            this.currentShape
                        )
                    )
                    {
                        this.TryMoveVisualShape
                        (
                            (int)MoveDirection.HorizontalMoveDirection.Left,
                            (int)MoveDirection.VerticalMoveDirection.Dont,
                            this.currentShape
                        );
                    }
                }
                else
                {
                    if
                    (
                        await this.TryMoveShape
                        (
                            (int)MoveDirection.HorizontalMoveDirection.Right,
                            (int)MoveDirection.VerticalMoveDirection.Dont,
                            this.currentShape
                        )
                    )
                    {
                        this.TryMoveVisualShape
                        (
                            (int)MoveDirection.HorizontalMoveDirection.Right,
                            (int)MoveDirection.VerticalMoveDirection.Dont,
                            this.currentShape
                        );
                    }
                }
            }
            else
            {
                if (delta.y > 0)
                {
                    if (await this.TryRotateShapeCounterClockWise(this.currentShape))
                    {
                        this.TryRotateVisualShapeCounterClockWise(this.currentShape);
                    }
                }
                else
                {
                    if
                    (
                         await this.TryMoveShape
                         (
                             (int)MoveDirection.HorizontalMoveDirection.Dont,
                             (int)MoveDirection.VerticalMoveDirection.Down,
                             this.currentShape
                         )
                    )
                    {
                        this.TryMoveVisualShape
                        (
                            (int)MoveDirection.HorizontalMoveDirection.Dont,
                            (int)MoveDirection.VerticalMoveDirection.Down,
                            this.currentShape
                        );
                    }
                }
            }
        }
        finally
        {
            this.isProcessingInput = false;
        }
    }

    #endregion

    #region private Game Flow Functions

    private async Task GameTicksHandler()
    {
        while (true)
        {
            await Task.Delay((int)(800 * Math.Pow(0.9, this.level)));

            if (this.isFalling)
            {
                this.isFalling =
                    await this.TryMoveShape
                    (
                        (int)MoveDirection.HorizontalMoveDirection.Dont,
                        (int)MoveDirection.VerticalMoveDirection.Down,
                        this.currentShape
                    );
            }
            else
            {
                this.StopVisualShapeFall();

                foreach (Block block in this.currentShape)
                {
                    block.IsStopped = true;
                }

                if (this.IsARowFull())
                    await this.FullRowHandler();

                if (!this.TrySpawnBlock())
                {
                    await this.RestartGame();
                    continue;
                }
            }
        }
    }
    private async Task RestartGame()
    {
        foreach (Block block in this.Matrix.OfType<Block>())
        {
            Destroy(block.Visual);
        }

        foreach (Block block in this.nextShape)
        {
            Destroy(block.Visual);
        }

        foreach (Block block in this.currentShape)
        {
            Destroy(block.Visual);
        }

        this.nextShape = new Block[4];
        this.currentShape = new Block[4];
        this.Matrix = new Block[10, 20];

        this.fullRowIDs.Clear();
        this.isFalling = false;

        this.level = 0;
        this.currentScore = 0;

        this.HandleInfoText();
        this.CreatePreview();
        this.TrySpawnBlock();
    }

    #endregion

    #region private Block Spawning Functions

    private void NewSquares(Block[] currentShape, Vector3 StartPosition)
    {
        List<GameObject> visualBlocksList = new List<GameObject>();

        foreach (Block block in currentShape)
        {
            Vector3 VisualPlacementPosition = StartPosition + new Vector3(block.PositionX * this.BlockLength, block.PositionY * -this.BlockLength, -1f);

            GameObject CurrentVisualBlock = Instantiate(this.Square, VisualPlacementPosition, Quaternion.identity);

            if (!CurrentVisualBlock.TryGetComponent(out SpriteRenderer Renderer))
                Debug.LogWarning("[e] Sprite has no renderer / Can`t give color");
            else
                Renderer.color = new Color
                (
                    block.TcpWallData[2] / 255f,
                    block.TcpWallData[3] / 255f,
                    block.TcpWallData[4] / 255f
                );

            CurrentVisualBlock.transform.SetParent(this.transform);

            block.Visual = CurrentVisualBlock;
        }
    }

    private bool TrySpawnBlock()
    {
        this.SwitchPreview();
        this.PlaceCurrentSquares(this.BoardStartPosition);

        foreach (Block block in this.currentShape)
        {
            Block? existing = this.Matrix[block.PositionX, block.PositionY];

            if (existing != null && existing.IsStopped)
                return false;
        }

        foreach (Block block in this.currentShape)
        {
            this.Matrix[block.PositionX, block.PositionY] = block;
        }

        this.isFalling = true;
        return true;
    }

    private void PlaceCurrentSquares(Vector3 startPosition)
    {
        foreach (Block block in this.currentShape)
        {
            GameObject visualBlock = block.Visual;

            Vector3 VisualPlacementPosition = startPosition + new Vector3(block.PositionX * this.BlockLength, block.PositionY * -this.BlockLength, -1f);

            visualBlock.transform.SetParent(null);
            visualBlock.transform.position = VisualPlacementPosition;
            visualBlock.transform.SetParent(this.transform);

            block.Visual = visualBlock;
        }
    }

    #endregion

    #region private Matrix Shape Movement Functions

    private async Task<bool> TryMoveShape(int horizontalDirection, int verticalDirection, Block[] currentBlocks)
    {
        await this.boardLock.WaitAsync();

        try
        {
            int directionX = horizontalDirection;
            int directionY = verticalDirection;

            foreach (Block block in currentBlocks)
            {
                int newX = block.PositionX + directionX;
                int newY = block.PositionY + directionY;

                if (newX < 0 || newX >= this.Matrix.GetLength(0) || newY < 0 || newY >= this.Matrix.GetLength(1))
                    return false;


                Block? destination = this.Matrix[newX, newY];

                if (destination != null && !currentBlocks.Contains(destination) && destination.IsStopped)
                    return false;
            }

            foreach (Block block in currentBlocks)
            {
                this.Matrix[block.PositionX, block.PositionY] = null;
            }

            foreach (Block block in currentBlocks)
            {
                block.PositionX = (block.PositionX + directionX);
                block.PositionY = (block.PositionY + directionY);

                this.Matrix[block.PositionX, block.PositionY] = block;
            }

            if (directionX != 0)
                if (this.CheckIfClearBelow(currentBlocks))
                    this.isFalling = true;
        }
        finally
        {
            this.boardLock.Release();
        }

        return true;
    }

    private async Task FullRowHandler()
    {
        int offset = 0;

        this.rowsAnimating.Clear();

        foreach (int row in this.fullRowIDs)
        {
            this.rowsAnimating.Add(row);
        }

        this.fullRowAnimationTime = 0f;
        this.animateFullRow = true;

        await Task.Delay(3000);

        foreach (int row in this.fullRowIDs)
        {
            for (int col = 0; col < this.Matrix.GetLength(0); col++)
            {
                Destroy(this.Matrix[col, row + offset].Visual);
                this.Matrix[col, row + offset] = null;
            }

            List<int> rowsAboveFullRows = Enumerable.Range(0, row + offset).ToList(); // Asked AI whats the fastet way to create a list of ints as 0-x
            List<Block> movableRowsShape = new List<Block>();

            foreach (int downMovableRow in rowsAboveFullRows)
            {
                for (int col = 0; col < this.Matrix.GetLength(0); col++)
                {
                    if (this.Matrix[col, downMovableRow] != null)
                        movableRowsShape.Add(this.Matrix[col, downMovableRow]);
                }
            }

            if
            (
                await this.TryMoveShape
                    (
                        (int)MoveDirection.HorizontalMoveDirection.Dont,
                        (int)MoveDirection.VerticalMoveDirection.Down,
                        movableRowsShape.ToArray()
                    )
            )
            {
                this.TryMoveVisualShape
                    (
                        (int)MoveDirection.HorizontalMoveDirection.Dont,
                        (int)MoveDirection.VerticalMoveDirection.Down,
                        movableRowsShape.ToArray()
                    );
            }
        }

        this.HandleInfoText();
        this.fullRowIDs.Clear();
    }

    private async Task<bool> TryRotateShapeCounterClockWise(Block[] shape)
    {
        await this.boardLock.WaitAsync();

        try
        {
            if (!this.CheckIfClearBelow(shape))
                return false;

            int xPivot = 0;
            int yPivot = 0;

            int xMovingVector = 0;
            int yMovingVector = 0;

            foreach (Block block in shape)
            {
                if (block.IsRotateable == true)
                {
                    if (block.IsPivot)
                    {
                        xPivot = block.PositionX;
                        yPivot = block.PositionY;
                    }
                }
                else
                    return false;
            }

            List<(int, int)> movingVectors = new List<(int, int)>();

            foreach (Block block in shape)
            {
                xMovingVector = block.PositionY - yPivot;
                yMovingVector = -(block.PositionX - xPivot);

                int newX = xPivot + xMovingVector;
                int newY = yPivot + yMovingVector;

                if (newX < 0 || newX >= this.Matrix.GetLength(0) || newY < 0 || newY >= this.Matrix.GetLength(1))
                    return false;


                Block? destination = this.Matrix[newX, newY];

                if (destination != null && !shape.Contains(destination) && destination.IsStopped)
                    return false;

                movingVectors.Add((xMovingVector, yMovingVector));
            }

            foreach (Block block in shape)
            {
                this.Matrix[block.PositionX, block.PositionY] = null;
            }

            for (int i = 0; i < shape.Length; i++)
            {
                shape[i].PositionX = xPivot + movingVectors[i].Item1;
                shape[i].PositionY = yPivot + movingVectors[i].Item2;

                this.Matrix[xPivot + movingVectors[i].Item1, yPivot + movingVectors[i].Item2] = shape[i];
            }
        }
        finally
        {
            this.boardLock.Release();
        }

        return true;
    }

    #endregion

    #region private Visual Shape Movement Functions 
    private void VisualShapeFall()
    {
        float duration = 0.8f * Mathf.Pow(0.9f, this.level);

        if (this.currentShape == null)
            return;

        float distance = this.BlockLength;
        float speed = distance / duration;

        foreach (Block block in this.currentShape)
        {
            if (block.Visual == null)
                continue;

            float targetY = this.BoardStartPosition.y - block.PositionY * distance;
            float newY = block.Visual.transform.position.y - speed * Time.deltaTime;

            block.Visual.transform.position = new Vector3(
                block.Visual.transform.position.x,
                Mathf.Max(newY, targetY),
                block.Visual.transform.position.z
            );
        }
    }

    private bool TryMoveVisualShape(int horizontalDirection, int verticalDirection, Block[] shape)
    {
        if (horizontalDirection == 0)
        {
            if (shape == null)
                return false;

            float distance = this.BlockLength * -verticalDirection;

            foreach (Block block in shape)
            {
                if (block.Visual == null)
                    continue;

                float targetY = this.BoardStartPosition.y + block.PositionY * distance;
                float newY = block.Visual.transform.position.y + distance;

                block.Visual.transform.position = new Vector3(
                    block.Visual.transform.position.x,
                    Mathf.Max(newY, targetY),
                    block.Visual.transform.position.z
                );
            }
        }

        else if (verticalDirection == 0)
        {
            if (shape == null)
                return false;

            float distance = this.BlockLength * horizontalDirection;

            foreach (Block block in shape)
            {
                if (block.Visual == null)
                    continue;

                float targetX = this.BoardStartPosition.x + block.PositionX * Math.Abs(distance);
                float newX = block.Visual.transform.position.x + distance;

                if (horizontalDirection == 1)
                    block.Visual.transform.position =
                            new Vector3(
                                Mathf.Max(newX, targetX),
                                block.Visual.transform.position.y,
                                block.Visual.transform.position.z
                            );

                else if (horizontalDirection == -1)
                    block.Visual.transform.position =
                        new Vector3(
                            Mathf.Min(newX, targetX),
                            block.Visual.transform.position.y,
                            block.Visual.transform.position.z
                        );
            }
        }

        return true;
    }

    private void StopVisualShapeFall()
    {
        foreach (Block block in this.currentShape)
        {
            Vector3 targetPosition =
                this.BoardStartPosition +
                new Vector3(block.PositionX * this.BlockLength, block.PositionY * -this.BlockLength, -1f);

            block.Visual.transform.position = targetPosition;
        }
    }

    private bool TryRotateVisualShapeCounterClockWise(Block[] shape)
    {

        Vector3 pivot = Vector3.zero;

        foreach (Block block in shape)
        {
            if (!block.IsRotateable)
                return false;

            if (block.IsPivot)
                pivot = block.Visual.transform.position;
        }

        Vector3[] newPositions = new Vector3[shape.Length];

        for (int i = 0; i < shape.Length; i++)
        {
            Vector3 relative =
                shape[i].Visual.transform.position - pivot;

            Vector3 rotated = new Vector3(
                -relative.y,
                relative.x,
                0f
            );

            newPositions[i] = pivot + rotated;
        }

        for (int i = 0; i < shape.Length; i++)
        {
            shape[i].Visual.transform.position = newPositions[i];
        }

        return true;
    }

    #endregion private Visual Shape Movement Functions 

    #region private UI Functions
    private void HandleInfoText()
    {
        switch (this.fullRowIDs.Count)
        {
            case 0:
                this.scoreText.text = $"Score: {this.currentScore}";
                break;
            case 1:
                this.currentScore += 100 * (this.level + 1);
                this.scoreText.text = $"Score: {this.currentScore}";
                break;
            case 2:
                this.currentScore += 300 * (this.level + 1);
                this.scoreText.text = $"Score: {this.currentScore}";
                break;
            case 3:
                this.currentScore += 500 * (this.level + 1);
                this.scoreText.text = $"Score: {this.currentScore}";
                break;
            case 4:
                this.currentScore += 800 * (this.level + 1);
                this.scoreText.text = $"Score: {this.currentScore}";
                break;
        }

        this.rowsClearedSum += this.fullRowIDs.Count;
        this.level = this.rowsClearedSum / 10;

        this.lvlText.text = $"LVL: {this.level}";
    }

    private void CreatePreview()
    {
        System.Random random = new System.Random();

        Block[] shape = Shapes._Shapes[random.Next(0, Shapes._Shapes.Count)];
        Block[] newBlocks = shape.Select(block => Block.Clone(block)).ToArray();

        this.nextShape = newBlocks;

        Vector3 startposition = this.BoardStartPosition + new Vector3(1.2f, 0.9f, -0.02f);

        this.NewSquares(this.nextShape, startposition);
    }

    private void SwitchPreview()
    {
        this.currentShape = this.nextShape;
        this.CreatePreview();
    }

    private void AnimateFullRows()
    {
        bool isWhite = false;
        List<int[]> originalcolors = new List<int[]>();

        foreach (int row in this.fullRowIDs)
        {
            for (int col = 0; col < 10; col++)
            {
                Block currentBlock = this.Matrix[col, row];
                int[] originalColor = new int[3] { currentBlock.TcpWallData[2], currentBlock.TcpWallData[3], currentBlock.TcpWallData[4] };

                originalcolors.Add(originalColor);
            }
        }

        this.fullRowAnimationTime += Time.deltaTime;

        float t = Mathf.Clamp01(
            this.fullRowAnimationTime / this.fullRowAnimationDuration
        );

        if (t < 0.25f)
        {
            foreach (int row in this.fullRowIDs)
            {
                for (int col = 0; col < 10; col++)
                {
                    Block currentBlock = this.Matrix[col, row];

                    currentBlock.Visual.TryGetComponent(out SpriteRenderer spriteRenderer);
                    spriteRenderer.color = new Color(1, 1, 1);
                }
            }
        }
        else if (t < 0.5f)
        {
            int counter = 0;

            foreach (int row in this.fullRowIDs)
            {
                for (int col = 0; col < 10; col++)
                {
                    Block currentBlock = this.Matrix[col, row];

                    currentBlock.Visual.TryGetComponent(out SpriteRenderer spriteRenderer);
                    spriteRenderer.color = new Color(originalcolors[counter][0] / 255f, originalcolors[counter][1] / 255f, originalcolors[counter][2] / 255f);

                    counter++;
                }
            }
        }
        else if (t < 0.75f)
        {
            foreach (int row in this.fullRowIDs)
            {
                for (int col = 0; col < 10; col++)
                {
                    Block currentBlock = this.Matrix[col, row];

                    currentBlock.Visual.TryGetComponent(out SpriteRenderer spriteRenderer);
                    spriteRenderer.color = new Color(1, 1, 1);
                }
            }
        }

        // Animation finished
        if (t >= 1f)
        {
            int counter = 0;

            foreach (int row in this.fullRowIDs)
            {
                for (int col = 0; col < 10; col++)
                {
                    Block currentBlock = this.Matrix[col, row];

                    currentBlock.Visual.TryGetComponent(out SpriteRenderer spriteRenderer);
                    spriteRenderer.color = new Color(originalcolors[counter][0] / 255f, originalcolors[counter][1] / 255f, originalcolors[counter][2] / 255f);

                    counter++;
                }
            }

            this.animateFullRow = false;
            this.fullRowAnimationTime = 0f;
            originalcolors.Clear();
        }
    }

    #endregion

    #region private Support Functions

    private bool CheckIfClearBelow(Block[] currentShape)
    {
        int directionY = 1;

        foreach (Block block in currentShape)
        {
            int newX = block.PositionX;
            int newY = block.PositionY + directionY;

            if (newX < 0 || newX >= this.Matrix.GetLength(0) || newY < 0 || newY >= this.Matrix.GetLength(1))
                return false;


            Block? destination = this.Matrix[newX, newY];

            if (destination != null && !currentShape.Contains(destination) && destination.IsStopped)
                return false;
        }

        return true;
    }

    private bool IsARowFull()
    {
        bool isfull = false;

        for (int row = 0; row < this.Matrix.GetLength(1); row++)
        {
            isfull = true;

            for (int col = 0; col < this.Matrix.GetLength(0); col++)
            {
                if (this.Matrix[col, row] == null)
                {
                    isfull = false;
                    break;
                }
            }

            if (isfull)
                this.fullRowIDs.Add(row);
        }

        if (this.fullRowIDs.Count > 0)
            return true;
        else
            return false;
    }

    #endregion
}

