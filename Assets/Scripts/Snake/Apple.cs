using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Scripts.Snake
{
    public class Apple:FieldSquare
    {
        public GameObject Visual;

        public Apple(int positionX, int positionY, GameObject visual)
        {
            this.PositionX = positionX;
            this.PositionY = positionY;
            this.Visual = visual;
        }
    }
}
