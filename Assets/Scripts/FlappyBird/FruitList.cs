using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "FruitList", menuName = "Scriptable Objects/FruitList")]
public class FruitList : ScriptableObject
{
    public List<Fruit> FruitSprites;
}

[System.Serializable]
public struct Fruit
{
    public int Score;
    public Sprite Sprite;
}