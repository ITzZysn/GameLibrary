using System;
using UnityEngine;

public class BirdMovement : MonoBehaviour
{
    public Action PointGainAction;
    private float gravity = 5.5f;
    private float speed = 0f;

    private void Start()
    {
        InputCollector.Instance.ActionReceivedInputPress += this.ProcessInput;
    }

    private void Update()
    {
        this.BirdFlight();
    }

    private void ProcessInput()
    {
        this.speed = 3f;                
    }

    private void BirdFlight()
    {
        float newY = this.transform.position.y + this.speed * Time.deltaTime;

        this.transform.position = new Vector3
            (
                this.transform.position.x,
                newY,
                this.transform.position.z
            );
            
        this.speed -= this.gravity * Time.deltaTime;
    }
     
    private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out FlappyIDs flappyID))
            if (flappyID.ID == "Pipe")
                this.Collision();
    }

    private void OnTriggerExit2D(UnityEngine.Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out FlappyIDs flappyID))
            if (flappyID.ID == "Gap")
                this.PointGainAction.Invoke();
    }

    private void Collision()
    {
        this.gameObject.SetActive(false);
    }
}