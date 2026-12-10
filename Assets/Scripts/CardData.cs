using UnityEngine;

public abstract class CardData : ScriptableObject
{
    public string displayName = "Card";
    public int cost = 3;
    public Sprite cardArt;
}