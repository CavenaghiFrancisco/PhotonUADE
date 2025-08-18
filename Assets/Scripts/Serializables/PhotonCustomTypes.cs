using System.IO;
using ExitGames.Client.Photon;
using UnityEngine;

public static class PhotonCustomTypes
{
    private const byte WEAPON_CODE = (byte)1;
    private const byte ARMOR_CODE = (byte)2;
    private const byte CONSUMABLE_CODE = (byte)3;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterAll()
    {
        PhotonPeer.RegisterType(typeof(WeaponData), WEAPON_CODE, SerializeWeapon, DeserializeWeapon);
        PhotonPeer.RegisterType(typeof(ArmorData), ARMOR_CODE, SerializeArmor, DeserializeArmor);
        PhotonPeer.RegisterType(typeof(ConsumableData), CONSUMABLE_CODE, SerializeConsumable, DeserializeConsumable);
    }

    private static byte[] SerializeWeapon(object obj)
    {
        var d = (WeaponData)obj;
        using var ms = new MemoryStream(64);
        using var w = new BinaryWriter(ms);
        w.Write(d.version);
        w.Write(d.id);
        w.Write(d.damage);
        w.Write(d.fireRate);
        w.Write((byte)d.rarity);
        w.Write(d.displayName ?? string.Empty); 
        return ms.ToArray();
    }

    private static object DeserializeWeapon(byte[] data)
    {
        using var ms = new MemoryStream(data);
        using var r = new BinaryReader(ms);
        WeaponData d;
        d.version = r.ReadByte();
        d.id = r.ReadInt32();
        d.damage = r.ReadSingle();
        d.fireRate = r.ReadSingle();
        d.rarity = (WeaponRarity)r.ReadByte();
        d.displayName = r.ReadString();
        return d;
    }

    private static byte[] SerializeArmor(object obj)
    {
        var d = (ArmorData)obj;
        using var ms = new MemoryStream(48);
        using var w = new BinaryWriter(ms);
        w.Write(d.version);
        w.Write(d.id);
        w.Write(d.defense);
        w.Write(d.weight);
        w.Write((byte)d.slot);
        w.Write(d.durability);
        return ms.ToArray();
    }

    private static object DeserializeArmor(byte[] data)
    {
        using var ms = new MemoryStream(data);
        using var r = new BinaryReader(ms);
        ArmorData d;
        d.version = r.ReadByte();
        d.id = r.ReadInt32();
        d.defense = r.ReadSingle();
        d.weight = r.ReadSingle();
        d.slot = (ArmorSlot)r.ReadByte();
        d.durability = r.ReadSingle();
        return d;
    }

    private static byte[] SerializeConsumable(object obj)
    {
        var d = (ConsumableData)obj;
        using var ms = new MemoryStream(48);
        using var w = new BinaryWriter(ms);
        w.Write(d.version);
        w.Write(d.id);
        w.Write((byte)d.effect);
        w.Write(d.potency);
        w.Write(d.duration);
        w.Write(d.stackCount);
        return ms.ToArray();
    }

    private static object DeserializeConsumable(byte[] data)
    {
        using var ms = new MemoryStream(data);
        using var r = new BinaryReader(ms);
        ConsumableData d;
        d.version = r.ReadByte();
        d.id = r.ReadInt32();
        d.effect = (ConsumableEffect)r.ReadByte();
        d.potency = r.ReadSingle();
        d.duration = r.ReadSingle();
        d.stackCount = r.ReadByte();
        return d;
    }
}
