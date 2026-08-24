using System;
using TMPro;
using UnityEngine;

public class BirdMovement : MonoBehaviour
{
    public Action PointGainAction;
    public Action CollisionAction;

    private float gravity = 5.5f;
    private float speed = 0f;
    private float rotationVelocity;

    private void Start()
    {
        InputCollector.Instance.ActionReceivedInputPress += this.ProcessInput;
    }

    private void Update()
    {
        this.BirdFlight();
        this.UpdateBirdRotation();
    }

    private void UpdateBirdRotation() //AI
    {

        float targetAngle = Mathf.Clamp(this.speed * 10f, -90f, 30f); 

        float currentAngle = this.transform.eulerAngles.z;

        float newAngle = Mathf.SmoothDampAngle(
            currentAngle,
            targetAngle,
            ref this.rotationVelocity,
            0.15f
        );

        this.transform.rotation = Quaternion.Euler(0f, 0f, newAngle);
        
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
                this.CollisionAction.Invoke();
    }

    private void OnTriggerExit2D(UnityEngine.Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out FlappyIDs flappyID))
            if (flappyID.ID == "Gap")
                this.PointGainAction.Invoke();
    }

    
}