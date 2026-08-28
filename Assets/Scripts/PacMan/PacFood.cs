using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class PacFood : Tile
{
    public bool IsVisible { get; private set; } = false;

    private float VisibilityTime = 10f;

    private float timer = 0;

    private void Start()
    {
        this.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (this.IsVisible)
        {
            this.timer += Time.deltaTime;

            if (this.timer >= this.VisibilityTime)
            {
                this.timer = 0;
                this.MakeInvisible();
            }
        }
    }

    public void MakeVisible()
    {
        this.IsVisible = true;
        this.gameObject.SetActive(true);
    }

    public void MakeInvisible()
    {
        this.IsVisible = false;
        this.gameObject.SetActive(false);
    }
}

