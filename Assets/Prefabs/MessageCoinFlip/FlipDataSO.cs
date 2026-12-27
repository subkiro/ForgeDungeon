using System;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Scriptable Objects/FlipData SO")]

public class FlipDataSO : ScriptableObject
{
   public List<FlipCoinData>FlipCoinDatas;
}

[Serializable]
public class FlipCoinData
{
    public FlipCoinID ID;
    public string CoinName;
    public Sprite CoinUI;

    public Texture2D Sheet;
    public Sprite[] AA;
    public Sprite[] AB;
    public Sprite[] BB;
    public Sprite[] BA; 
    

}

public enum FlipCoinID
{
    Gold,
    Arcane,
    BronzeDragon,
    EmerlandLeaf,
    SilverMoon,
    RubySun

}
