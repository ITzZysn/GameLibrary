using System;
using UnityEngine;

public class PacmanCalculation : MonoBehaviour
{
    private float timer;
    private float tickRate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.timer += Time.deltaTime;

        if (this.timer >= this.tickRate)
        {
            this.timer -= this.tickRate;
            this.GameTick();
        }

        this.UpdateVisuals();
    }

    private void GameTick()
    {
        throw new NotImplementedException();
    }

    private void UpdateVisuals()
    {
        throw new NotImplementedException();
    }
}
