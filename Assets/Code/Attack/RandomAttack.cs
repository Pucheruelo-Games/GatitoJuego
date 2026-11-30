using Code;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
using Random = UnityEngine.Random;

public class RandomAttack : Attack
{
    [SerializeField] private AttackEntry[] attacks;
    private Attack _currentAttack = null;

    public override void Init(float multiplier)
    {
        AttackMultiplier = multiplier;
        foreach (AttackEntry a in attacks)
        {
            a.attack.Init(multiplier);
        }
    }
    
    public Attack GetRandomAttack()
    {
        float totalChance = 0f;

        foreach (AttackEntry ae in attacks)
        {
            totalChance += ae.chance;
        }
            
        if (totalChance <= 0f) return attacks[0].attack;
            
        float random = UnityEngine.Random.Range(0f, totalChance);

        foreach (AttackEntry ae in attacks)
        {
            random -= ae.chance;

            if (random <= 0f) return ae.attack;
        }
            
        return attacks[0].attack;
    }

    public override bool IsEnemyInRange(out IDamageable target)
    {
        if (!_currentAttack) _currentAttack = GetRandomAttack();
        
        return _currentAttack.IsEnemyInRange(out target);
    }

    public override void Perform()
    {
        if (!_currentAttack) _currentAttack = GetRandomAttack();
        
        _currentAttack.Perform();

        _currentAttack = null;
    }

    [Serializable]
    private struct AttackEntry
    {
        [SerializeField] public Attack attack;
        [SerializeField, Range(0f,100f)] public float chance;  
    }
}
