using UnityEngine;
using TMPro;

public class ChallengeTImer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float time;
    [SerializeField] private float endTime = 10f;
    [SerializeField] public TMP_Text TimerTxt;
    private bool challengeHasEnded;
    void Update()
    {
        // timer will count up to what ever endTime is (its changaable)
        if (challengeHasEnded)
        {
            return;
        }
        time += Time.deltaTime;
        TimerTxt.text = Mathf.Floor(time).ToString();
        if (time >= endTime)
        {
            challengeHasEnded = true;
            LevelMenu.Instance.DailyModeEnd(); // once the timer ends run DaileyModeEnd 
        }
    }
}
