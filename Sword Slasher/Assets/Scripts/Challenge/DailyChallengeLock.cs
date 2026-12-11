using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DailyChallengeLock : MonoBehaviour
{
    [SerializeField] private Button enterButton;

    [Header("Optional")]
    [SerializeField] private TMP_Text cooldownLabel;
    [SerializeField] private string availableText = "Daily Challenge";
    [SerializeField] private float refreshInterval = 1f;

    private float timer;

    private static bool DailyLockEnabled => SaveSystem.isDailyMode;

    private DateTime NextAvailableUtc =>
        new DateTime(SaveSystem.playerData.dailyChallengeNextAvailableUtcTicks, DateTimeKind.Utc);

    public bool IsAvailable => DateTime.UtcNow >= NextAvailableUtc;
    public TimeSpan TimeRemaining => IsAvailable ? TimeSpan.Zero : NextAvailableUtc - DateTime.UtcNow;

    private void OnEnable() => Refresh();

    private void Update()
    {
        timer += Time.unscaledDeltaTime;
        if (timer < refreshInterval) return;
        timer = 0f;
        Refresh();
    }

    public void MarkUsed()
    {
        if (!DailyLockEnabled || !IsAvailable) return;
        SaveSystem.playerData.dailyChallengeNextAvailableUtcTicks = NextDailyReset(DateTime.UtcNow).Ticks;
        SaveSystem.saveData();
        Refresh();
    }

    [ContextMenu("Reset Cooldown")]
    public void ResetCooldown()
    {
        SaveSystem.playerData.dailyChallengeNextAvailableUtcTicks = 0;
        SaveSystem.saveData();
        Refresh();
    }

    private void Refresh()
    {
        bool available = IsAvailable;
        if (enterButton != null) enterButton.interactable = available;

        if (cooldownLabel != null)
        {
            if (available)
            {
                cooldownLabel.text = availableText;
            }
            else
            {
                var t = TimeRemaining;
                cooldownLabel.text = $"Available in {(int)t.TotalHours:00}:{t.Minutes:00}:{t.Seconds:00}";
            }
        }
    }

    private static DateTime NextDailyReset(DateTime nowUtc)
    {
        return nowUtc.ToLocalTime().Date.AddDays(1).ToUniversalTime();
    }
}
