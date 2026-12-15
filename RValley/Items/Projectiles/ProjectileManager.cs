using System.Collections.Generic;

namespace RValley.Items.Projectiles;

public static class ProjectileManager
{
    private static List<Projectile> _projectiles;

    public static void Init()
    {
        _projectiles = new List<Projectile>();
    }

    public static void Add(Projectile projectile)
    {
        _projectiles.Add(projectile);
    }

    public static void Update()
    {
        for (var i = _projectiles.Count - 1; i >= 0; i--)
        {
            if (_projectiles[i].Update())
                _projectiles.RemoveAt(i);
        }
    }


}