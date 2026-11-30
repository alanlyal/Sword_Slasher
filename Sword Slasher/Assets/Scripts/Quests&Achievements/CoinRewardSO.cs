using UnityEngine;

[CreateAssetMenu(fileName = "CoinReward", menuName = "Sword Slasher/Rewards/Coins")]
public class CoinRewardSO : RewardSO
{
    public int amount;
    public override string Describe() => $"+{amount} Coins";
    public override void Grant()
    {
        CoinManager.Instance.AddCoins(amount);
        Debug.Log($"Granted {amount} Coins");
    }
}
