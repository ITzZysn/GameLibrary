using UnityEngine;

public class Block
{
    #region Public Varibles with Properties

    public int[] TcpWallData { get; private set; }

    public int PositionX
    {
        get
        {
            return this._positionX;
        }
        set
        {
            this._positionX = value;
            this.TcpWallData[0] = value;
        }
    }
    public int PositionY
    {
        get
        {
            return this._positionY;
        }
        set
        {
            this._positionY = value;
            this.TcpWallData[1] = value;
        }
    }

    public bool IsPivot { get; private set; }

    public bool IsRotateable { get; private set; }

    public GameObject Visual { get; set; }
    #endregion

    #region Public Varibles without Properties

    public bool IsStopped;
    #endregion

    #region Private Varibles

    private int _positionX;
    private int _positionY;
    #endregion

    #region Constructor

    public Block(int[] data, bool isPivot, bool isRotateable)
    {
        this.TcpWallData = data;

        this.PositionX = data[0];
        this.PositionY = data[1];

        this.IsPivot = isPivot;
        this.IsRotateable = isRotateable;
    }
    #endregion

    #region Public Functions
    public static Block Clone(Block template)
    {
        return new Block((int[])template.TcpWallData.Clone(), template.IsPivot, template.IsRotateable);
    }
    #endregion
}
