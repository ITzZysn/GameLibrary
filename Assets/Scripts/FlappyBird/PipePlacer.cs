using Unity.VisualScripting;
using UnityEngine;

public class PipePlacer : MonoBehaviour
{
    public GameObject Pipe;
    public GameObject Gap;

    private Vector2 startPostion = new (4f, 0f);
    private Vector2 endPosition = new(-9.5f, 0f);

    private float speed = 1.5f;
    private float duration = 13.5f / 1.5f;
    private float timer = 0f;
    private float minGapHeight = -3.5f;
    private float maxGapHeight = 3.5f;
    private float gapHeight = 0f;
    private float lastGapHeight = 0f;


    private void Start()
    {
        this.PairCreator(0f);
        this.PairCreator(4.5f);
        this.PairCreator(9f);
    }


    private void Update()
    {
        this.timer += Time.deltaTime;

        if (this.timer >= this.duration)
        {
            this.timer -= this.duration;

            this.PairCreator(0f);
            this.PairCreator(4.5f);
            this.PairCreator(9f);
        }
    }

    private void PairCreator(float offset)
    {     
        this.gapHeight = Mathf.Clamp(Random.Range(this.lastGapHeight - 1.8f, this.lastGapHeight + 1.8f), this.minGapHeight, this.maxGapHeight);

        GameObject instantiatedPipe = Instantiate(this.Pipe, this.startPostion + new Vector2(offset, this.gapHeight + 7f), Quaternion.identity);
        Movement pipeMovement = instantiatedPipe.AddComponent<Movement>();
        pipeMovement.Initialize(this.duration + offset / this.speed, this.startPostion + new Vector2(offset, this.gapHeight + 7f), this.endPosition + new Vector2(0, this.gapHeight + 7f));

        GameObject instantiatedGap = Instantiate(this.Gap, this.startPostion + new Vector2(offset, this.gapHeight), Quaternion.identity);
        Movement gapMovement = instantiatedGap.AddComponent<Movement>();
        gapMovement.Initialize(this.duration + offset / this.speed, this.startPostion + new Vector2(offset, this.gapHeight), this.endPosition + new Vector2(0, this.gapHeight));

        instantiatedPipe = Instantiate(this.Pipe, this.startPostion + new Vector2(offset, this.gapHeight - 7f), Quaternion.identity);
        pipeMovement = instantiatedPipe.AddComponent<Movement>();
        pipeMovement.Initialize(this.duration + offset / this.speed, this.startPostion + new Vector2(offset, this.gapHeight - 7f), this.endPosition + new Vector2(0, this.gapHeight - 7f));
    }
}
