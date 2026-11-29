using System;
using UnityEngine;

namespace BallBallSlice.Data
{
    [Serializable]
    public class TotalHpConfig
    {
        public float @base = 60f;
        public float exponent = 1.45f;
        public float bossMultiplier = 3f;
        public float miniBossMultiplier = 1.8f;
    }

    [Serializable]
    public class BouncingBallsConfig
    {
        public float countBase = 2f;
        public float countPerLevel = 0.25f;
        public int countMax = 7;
        public int smallBallHpThreshold = 64;
        public int maxSplitGenerationsSmall = 3;
        public int maxSplitGenerationsLarge = 4;
        public int minHpToSplit = 3;
        public float splitHpFraction = 0.5f;
        public float horizontalSpeedMin = 1.2f;
        public float horizontalSpeedMax = 2.0f;
        public float bounceHeightMin = 1.5f;
        public float bounceHeightMax = 3.0f;
        public float speedPerLevel = 0.015f;
        public float speedLevelCap = 1.6f;
    }

    [Serializable]
    public class FallingBlocksConfig
    {
        public float countBase = 10f;
        public float countPerLevel = 1f;
        public int countMax = 60;
        public float rowInterval = 1.2f;
        public float dangerLineY = -2.5f;
        public float iceBoxChance = 0.25f;
    }

    [Serializable]
    public class SnakeConfig
    {
        public float countBase = 8f;
        public float countPerLevel = 0.5f;
        public int countMax = 40;
        public float specialSegmentChance = 0.15f;
        public float zigzagAmplitude = 1.6f;
        public float dangerLineY = -2.5f;
    }

    [Serializable]
    public class ModeRotationConfig
    {
        public int forcedBallsUntilLevel = 3;
        public float ballsWeight = 0.5f;
        public float blocksWeight = 0.3f;
        public float snakeWeight = 0.2f;
        public int maxRepeat = 2;
    }

    [Serializable]
    public class PowerUpsConfig
    {
        public float durationSeconds = 8f;
        public int bombDamage = 9999;
    }

    [Serializable]
    public class BossConfig
    {
        public float actionInterval = 3f;
        public float phaseSpeedMultiplier = 1.3f;
        public int coinRewardFull = 30;
        public int coinRewardMini = 10;
    }

    [Serializable]
    public class SpeedConfig
    {
        public float @base = 1.0f;
        public float perLevel = 0.02f;
        public float max = 2.5f;
    }

    [Serializable]
    public class PlayerConfig
    {
        public int startingLives = 1;
        public float invincibilityDuration = 1f;
        public int bulletDamage = 8;
        public float fireRate = 4f;
        public float bulletSpeed = 14f;
    }

    [Serializable]
    public class BalanceData
    {
        public int version = 1;
        public TotalHpConfig totalHp = new TotalHpConfig();
        public BouncingBallsConfig bouncingBalls = new BouncingBallsConfig();
        public FallingBlocksConfig fallingBlocks = new FallingBlocksConfig();
        public SnakeConfig snake = new SnakeConfig();
        public ModeRotationConfig modeRotation = new ModeRotationConfig();
        public PowerUpsConfig powerUps = new PowerUpsConfig();
        public BossConfig boss = new BossConfig();
        public SpeedConfig speed = new SpeedConfig();
        public PlayerConfig player = new PlayerConfig();
    }

    // Tum denge degerleri Assets/Resources/Config/balance.json'dan okunur (bkz. PROMPT S4).
    public static class BalanceConfig
    {
        private static BalanceData _data;

        public static BalanceData Data
        {
            get
            {
                if (_data == null)
                {
                    Load();
                }

                return _data;
            }
        }

        private static void Load()
        {
            var json = Resources.Load<TextAsset>("Config/balance");
            _data = json != null ? JsonUtility.FromJson<BalanceData>(json.text) : new BalanceData();
        }

        public static int TotalHpForLevel(int level)
        {
            var c = Data.totalHp;
            return Mathf.Max(1, Mathf.RoundToInt(c.@base * Mathf.Pow(Mathf.Max(1, level), c.exponent)));
        }

        public static int BouncingBallCountForLevel(int level)
        {
            var c = Data.bouncingBalls;
            var count = c.countBase + level * c.countPerLevel;
            return Mathf.Clamp(Mathf.RoundToInt(count), 1, c.countMax);
        }

        public static int FallingBlockCountForLevel(int level)
        {
            var c = Data.fallingBlocks;
            var count = c.countBase + level * c.countPerLevel;
            return Mathf.Clamp(Mathf.RoundToInt(count), 1, c.countMax);
        }

        public static int SnakeSegmentCountForLevel(int level)
        {
            var c = Data.snake;
            var count = c.countBase + level * c.countPerLevel;
            return Mathf.Clamp(Mathf.RoundToInt(count), 1, c.countMax);
        }

        public static float SpeedMultiplierForLevel(int level)
        {
            var c = Data.speed;
            return Mathf.Min(c.@base * (1f + c.perLevel * level), c.@base * c.max);
        }
    }
}
