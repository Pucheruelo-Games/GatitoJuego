using Code;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

public class MoneyGenerator : Attack
{
    [SerializeField] int coinsGenerated;
    [SerializeField] private int maxCoinsGenerated;
    [SerializeField] private GameObject coinsPref;

    public override void Init(float multiplier)
    {
        AttackMultiplier = multiplier;
    }

    public override bool IsEnemyInRange(out IDamageable target)
    {
        target = null;
        return true;
    }

    public override void Perform()
    {
        int newCoins = Mathf.FloorToInt(coinsGenerated * AttackMultiplier);
        if (newCoins > maxCoinsGenerated) newCoins = maxCoinsGenerated;
        
        GameManager.Instance.Coins += newCoins;
        
        if (coinsPref)
        {
            GameObject coin = Instantiate(coinsPref, transform.position, Quaternion.identity);
            if (coin.TryGetComponent<Rigidbody2D>(out Rigidbody2D rbC))
            {
                rbC.AddForceY(2.5f, ForceMode2D.Impulse);
            }
            coin.GetComponentInChildren<TextMeshPro>().text = "+" + newCoins;
            Destroy(coin, 0.5f);
        }
    }
}
