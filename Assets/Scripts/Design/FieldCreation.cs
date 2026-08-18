using UnityEngine;

public class FieldCreation : MonoBehaviour
{
    public GameObject PlayingFieldSquare;

    public void Start()
    {
        this.CreateField();
    }

    private void CreateField()
    {
        for (int y = 0; y < 20; y++)
        {
            for (int x = 0; x < 10; x++)
            {
                Vector3 StartPosition = new(-1.8f, 4f, 0f);
                Vector3 SquareScale = this.PlayingFieldSquare.transform.localScale;

                Vector3 position = StartPosition + new Vector3(SquareScale.x * x, SquareScale.y * -y, -0.01f);

                GameObject CurrentSquare = Instantiate(this.PlayingFieldSquare, position, Quaternion.identity);

                CurrentSquare.transform.SetParent(this.transform);
            }
        }
    }
}
