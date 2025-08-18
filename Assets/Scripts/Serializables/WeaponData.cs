using UnityEngine;

public enum WeaponRarity : byte { Common, Rare, Epic, Legendary }

[System.Serializable]
public struct WeaponData
{
    public byte version;         
    public int id;               
    public float damage;
    public float fireRate;
    public WeaponRarity rarity;
    public string displayName;
}

public enum ArmorSlot : byte { Head, Chest, Legs, Arms }

[System.Serializable]
public struct ArmorData
{
    public byte version;         
    public int id;               
    public float defense;
    public float weight;
    public ArmorSlot slot;
    public float durability;
}

public enum ConsumableEffect : byte { Heal, Stamina, Mana, BuffDamage, BuffDefense }

[System.Serializable]
public struct ConsumableData
{
    public byte version;         
    public int id;               
    public ConsumableEffect effect;
    public float potency;        
    public float duration;     
    public byte stackCount;      
}


