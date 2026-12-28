using System;

public enum Move { None, Left, Right, Up, Skill }
public enum Ability { Parry, Dodge, Bash, Heal }

[Serializable]
public class Fighter
{
    public int hero, health, maxHealth, damage, shield, idle, upLock, skillLock;
    public int upHits, failures, dodges, damageTaken;
    public float critical;
    public Ability ability;
    public bool empowered;
    public int[] gear;
    public Move last;

    public bool Allows(Move move) => move >= Move.None && move <= Move.Skill &&
        !(move == Move.Up && upLock > 0 || move == Move.Skill && skillLock > 0);

    public int Strike(Move move, Move opponent)
    {
        last = move;
        idle = move == Move.None ? idle + 1 : 0;
        skillLock = Math.Max(0, skillLock - 1);
        upLock = Math.Max(0, upLock - 1);
        bool bonus = empowered;
        empowered = false;
        if (move != Move.Skill) { dodges = failures = 0; }
        bool incoming = opponent >= Move.Left && opponent <= Move.Up;
        if (move == Move.Skill)
        {
            switch (ability)
            {
                case Ability.Parry:
                    if (opponent == Move.Up)
                    {
                        failures = 0;
                        return (int)Math.Ceiling(damage * critical * 1.5f);
                    }
                    if (++failures == 2) { failures = 0; skillLock = 1; }
                    return 0;
                case Ability.Dodge:
                    empowered = incoming;
                    if (++dodges == 3) { skillLock = 2; dodges = 0; }
                    return 0;
                case Ability.Bash:
                    skillLock = 2;
                    return shield;
                case Ability.Heal:
                    skillLock = 2;
                    health = Math.Min(maxHealth, health + 3);
                    return 0;
            }
        }
        if (move == Move.Up) upLock = 1;
        if (move == Move.None || move == opponent) return 0;
        return bonus || move == Move.Up ? (int)Math.Ceiling(damage * critical) : damage;
    }

    public bool Blocks(Move attack) => last == Move.Skill &&
        (ability == Ability.Bash || ability == Ability.Dodge ||
         ability == Ability.Parry && attack == Move.Up);

    public void ApplyHit(int received, int dealt)
    {
        damageTaken = received;
        health = idle >= 6 ? 0 : Math.Max(0, health - received);
        if (last != Move.Up) return;
        upHits = dealt > 0 ? upHits + 1 : 0;
        if (upHits == 2) { upLock = 3; upHits = 0; }
    }
}

[Serializable]
public class Duel
{
    public const int ClashMs = 500;
    public const float ClashSeconds = ClashMs * .001f;
    public static bool CanChoose(double remainingMs) => remainingMs > 0 && remainingMs <= ClashMs;
    public const int AnimationMs = 1100;
    public Fighter[] fighters;
    public int round = 1, duration = 2000;
    public bool clash;
    public bool Finished => fighters[0].health <= 0 || fighters[1].health <= 0;

    public void Resolve(Move left, Move right)
    {
        Fighter a = fighters[0], b = fighters[1];
        if (!a.Allows(left)) left = Move.None;
        if (!b.Allows(right)) right = Move.None;
        clash = left == right && left >= Move.Left && left <= Move.Up;
        duration = clash ? Math.Max(500, duration - 500) : 2000;
        int first = a.Strike(left, right), second = b.Strike(right, left);
        if (a.Blocks(right)) second = 0;
        if (b.Blocks(left)) first = 0;
        a.ApplyHit(second, first);
        b.ApplyHit(first, second);
        round++;
    }
}

[Serializable]
public class Request
{
    public string token, code, command;
    public int round, hero;
    public int[] gear;
    public Move move;
}
[Serializable]
public class Snapshot
{
    public string token;
    public int seat, remaining, wins;
    public Duel duel;
}
[Serializable]
public class Entry
{
    public int health, damage, shield, wins, slot, owner = -1;
    public float critical;
    public Ability ability;
}
[Serializable]
public class Catalog
{
    public Entry[] heroes, items;
    public Fighter Create(int index, int[] gear, int wins)
    {
        if (index < 0 || index >= heroes.Length || heroes[index].wins > wins ||
            gear == null || gear.Length != 7) return null;
        Entry basic = heroes[index];
        var f = new Fighter { hero = index, gear = gear, damage = basic.damage,
            critical = basic.critical, ability = basic.ability, maxHealth = basic.health };
        for (int i = 0; i < gear.Length; i++)
        {
            int id = gear[i];
            if (id < 0 || id >= items.Length) return null;
            Entry item = items[id];
            if (item.slot != i || item.wins > wins || item.owner >= 0 && item.owner != index) return null;
            f.damage += item.damage;
            f.maxHealth += item.health;
            f.shield += item.shield;
        }
        f.health = f.maxHealth;
        return f;
    }
}
