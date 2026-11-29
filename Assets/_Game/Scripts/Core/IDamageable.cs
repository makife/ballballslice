namespace BallBallSlice.Core
{
    // Bullet'in tum hedef turlerini (top, blok, yilan segmenti) tek bir sekilde vurabilmesi icin.
    public interface IDamageable
    {
        void TakeDamage(int amount);
    }
}
