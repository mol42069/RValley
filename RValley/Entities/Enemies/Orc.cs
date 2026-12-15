namespace RValley.Entities.Enemies
{
    internal class Orc : Enemies
    {
        public Orc(int[] startingPos,int[] targetOffset, int aniCount)
        {
            base.targetOffset = targetOffset;

            damage = 50;

            speed = 5;
            hpMax = 500;
            hp = hpMax;
            reach = 200;
            distance = 1000000;
            position = startingPos;

            drawPosition = position;
            spriteScale = 1.0f;
            entityState = Enums.EntityState.IDLE_L;

            // HERE WE SET ALL THE ANIMATION VARIABLES.
            animationTimer = new System.Diagnostics.Stopwatch();
            animationTimer.Start();
            base.aniCount = aniCount;
            aniCountMax = 0;
            aniTimerMax = new long[(int)Enums.EntityState.MAX] { 50, 50, 100, 100 }; // 0 = RUN | 1 = IDLE | 2 = PATTACK | (see Enums.EntityState)
            lastMovement = new float[2] { 0, 0 };
            direction = false;

            hitBoxOffset = new int[2] { 60, 112 };
        }
    }
}