using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PipeMovement : MonoBehaviour
{
    private float timer;
    private float tickRate;
    private float speed;

    private Vector2 endPosition;

    public void Initialize(float duration, Vector2 startPosition, Vector2 endPosition)
    {
        float distance = Vector2.Distance(startPosition, endPosition);

        this.endPosition = endPosition;
        this.tickRate = duration;

        this.speed = distance / duration;
    }

    private void Update()
    {
        this.transform.position = Vector3.MoveTowards(
        this.transform.position,
        this.endPosition,
        this.speed * Time.deltaTime
        );

        this.timer += Time.deltaTime;

        if (this.timer >= this.tickRate)
        {
            this.timer -= this.tickRate;

            Destroy(this.gameObject);
        }
    }

    
}
