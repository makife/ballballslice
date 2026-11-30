namespace BallBallSlice.Equipment
{
    public enum EquipmentSlot
    {
        Weapon,
        Hat,
        Jacket,
        Pants,
        Shoes,
        Accessory,
        Drone
    }

    public enum ItemRarity
    {
        Common,
        Rare,
        Epic,
        Legendary
    }

    // PROMPT S5: hasar, atis hizi, mermi sayisi, kritik sansi, hareket hizi, coin bonusu,
    // miknatis menzili, can.
    public enum StatType
    {
        Damage,
        FireRate,
        BulletCount,
        CritChance,
        MoveSpeed,
        CoinBonus,
        MagnetRange,
        Health
    }

    // Sadece slot == Weapon olan item'larda kullanilir.
    public enum WeaponType
    {
        None,
        Classic,
        Shotgun,
        Boomerang,
        Saw,
        Rocket,
        Laser
    }

    // Sadece slot == Drone olan item'larda kullanilir.
    public enum DroneType
    {
        None,
        Gun,
        Coin,
        Shield
    }

    public enum UltimateType
    {
        GiantLaser,
        BulletStorm
    }
}
