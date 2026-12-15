namespace RValley
{
    public static class Enums
    {
        public enum EnemyType 
        {
            GOBLIN,
            MAX
        }
        public enum GoblinClass 
        {
            TORCH,
            TNT,
            MAX
        }
        public enum PlayerClass 
        {
            KNIGHT,
            MAX
        }
        public enum EntityState 
        { 
            RUN_R,
            RUN_L,
            IDLE_R,
            IDLE_L,
            P_ATTACK_R,
            P_ATTACK_L,
            DEAD,
            DEAD2,
            MAX = 4,
            MAX_A = 7
        }
        public enum GameState
        {
            MENU,
            IN_GAME,
            
            MAX
        }
        public enum FireBall {
            FIRE,
            FIREBALL,

            MAX
        
        }

        public enum Coords{
            X,
            Y
        }
    }
}
