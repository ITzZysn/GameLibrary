using Unity.VisualScripting;
using UnityEngine;

public class PipePlacer : MonoBehaviour
{
    public GameObject Pipe;

    private Vector2 startPostion = new (4f, 0f);
    private Vector2 endPosition = new(-9.5f, 0f);

    private float duration = 13.5f / 2.1f;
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
        this.gapHeight = Mathf.Clamp(Random.Range(this.lastGapHeight - 2, this.lastGapHeight + 2), this.minGapHeight, this.maxGapHeight);

        GameObject instantiatedPipe = Instantiate(this.Pipe, this.startPostion + new Vector2(offset, this.gapHeight + 6.5f), Quaternion.identity);
        PipeMovement pipeMovement = instantiatedPipe.AddComponent<PipeMovement>();
        pipeMovement.Initialize(this.duration + offset / 2.1f, this.startPostion + new Vector2(offset, this.gapHeight + 6.5f), this.endPosition + new Vector2(0, this.gapHeight + 6.5f));

        instantiatedPipe = Instantiate(this.Pipe, this.startPostion + new Vector2(offset, this.gapHeight - 6.5f), Quaternion.identity);
        pipeMovement = instantiatedPipe.AddComponent<PipeMovement>();
        pipeMovement.Initialize(this.duration + offset / 2.1f, this.startPostion + new Vector2(offset, this.gapHeight - 6.5f), this.endPosition + new Vector2(0, this.gapHeight - 6.5f));
    }
}
