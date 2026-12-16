using System.Collections.Generic;

namespace RValley.Entities;

public static class PlayerManager
{
    // This basically just saves our player, so that we don't need to find it.
    public static List<Player> Players;
    
    public static void Init()
    {
        Players = new List<Player>();
    }
    
    public static void Add(Player player){
        Players.Add(player);
    }
    
    public static void Remove(Player player){
        Players.Remove(player);
    }
}