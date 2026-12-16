using System;
using System.Threading;

namespace RValley;

public static class Utils
{
    private static String _message = "";
    public static bool Running = true;
    private static Thread _printThread;

    public static void StartCoutLoop()
    {
        _printThread = new Thread(CoutLoop);
        _printThread.Start();
    }

    public static void Print(String message)
    {
        _message = message;
    }

    private static void CoutLoop()
    {
        while (Running)
        {
            if (!_message.Equals(""))
            {
                Console.WriteLine(_message);
                _message = "";
            }
        }
    }

    public static int CalcDamage(int baseDamage, double critChance, double critBonus)
    {
        var damage = baseDamage;
                                                                                                                        
        var random = new Random();
        
        if (random.Next(100) < (critChance * 100))
        {
            // 20% chance
            damage = (int)(damage * critBonus);
        }
        
        return damage;
    }
}