using UnityEngine;

public class BGPlacer : MonoBehaviour
{
    public GameObject BackGround;

    private Vector2 startPostion = new(5.9f, 0f);
    private Vector2 endPosition = new(-12f, 0f);

    private float duration = 18f;
    private float timer = 0f;
    private bool isRotatedLeft;

    private void Start()
    {
        this.Creator(0f, new(0f, 0f, 90f));
        this.Creator(18f, new(180f, 0f, -90f));

        this.isRotatedLeft = false;
    }


    private void Update()
    {
        this.timer += Time.deltaTime;

        if (this.timer >= this.duration)
        {
            this.timer -= this.duration;

            if(this.isRotatedLeft)
                this.Creator(18f, new(180f, 0f, -90f));
            else
                this.Creator(18f, new(0f, 0f, 90f));

            this.isRotatedLeft = !this.isRotatedLeft;
        }
    }

    private void Creator(float offset, Vector3 rotation)
    {
        GameObject instantiatedPipe = Instantiate(this.BackGround, this.startPostion + new Vector2(offset, 0f), Quaternion.identity);
        Movement pipeMovement = instantiatedPipe.AddComponent<Movement>();
        pipeMovement.Initialize(this.duration + offset, this.startPostion + new Vector2(offset, 0f), this.endPosition);

        instantiatedPipe.transform.SetParent(this.transform);
        instantiatedPipe.transform.Rotate(rotation);

    }
}
