using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class LevelMenu : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private GameObject optionPanel;
    [SerializeField] private GameObject statPanel;
    [SerializeField] private GameObject customizationPanel;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject QuestPanel;
    [SerializeField] private GameObject LeaderBoardPanel;
    [SerializeField] private GameObject ShopPanel;
    [SerializeField] private GameObject ExtraPanel;
    [SerializeField] private GameObject ChallengeOverPanel;

    [Header("Audio")]
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider bgmSlider;
    public AudioMixer audioMixer;

    float sfxValue;
    float bgmValue;

    [Header("Stats")]
    [SerializeField] public int level = 1;
    [SerializeField] public int levelXp = 100;
    [SerializeField] public int xp;
    [SerializeField] public int passiveXP;
    [SerializeField] public int skillPoints = 0;
    [SerializeField] public int xpPerClick = 10;
    [SerializeField] public int passiveClick = 0;
    [SerializeField] public int totalClicks;
    [SerializeField] public int totalPassiveClicks;
    [SerializeField] public int upgradesOwned;


    //New Daily Stuff
    [Header("Daily Mode")]
    public bool isDailyMode = false;
    public int dailyXP = 0;
    //DailyTimerHere

    //allows the level menu to be called by other classes to use the public variables
    [Header("XP bar")]
    [SerializeField] private Slider xpBar;
    [Header("Level Text")]
    [SerializeField] private TMP_Text lvTxt;

    [Header("passive click")]
    [SerializeField] private GameObject autoClickSword;
    [SerializeField] private Animator autoClickAnimator;
    private int previousLevelUpXp = 0;

    private float timer = 0f;
    private float interval = 1f;

    private static LevelMenu instance;
    public static LevelMenu Instance
    {
        get
        {
            if (instance != null) { return instance; }
            instance = FindAnyObjectByType(typeof(LevelMenu)) as LevelMenu;
            if (instance == null) { Debug.Log("LevelMenu not found"); }

            return instance;
        }
    }

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        isDailyMode = SaveSystem.isDailyMode;

        //Reset Everything to Default for Daily Mode
        if (isDailyMode)
        {
            tutorialPanel.SetActive(false);
            level = 1;
            levelXp = 100;
            xp = 0;
            xpPerClick = 10;
            totalClicks = 0;
            upgradesOwned = 0;
            previousLevelUpXp = 0;
        }

        else if (SaveSystem.isContinuing)
        {
            LoadGame(SaveSystem.playerData);
            tutorialPanel.SetActive(false);
        }

        else
        {
            //ensuring the values are what they should be at start
            level = 1;
            levelXp = 100;
            xp = 0;
            xpPerClick = 10;
            totalClicks = 0;
            previousLevelUpXp = 0; // resets the xpBar to 0 when the game starts
            SaveSystem.playerData.cosmeticsBought.Clear(); // resets bought items
            ResetXpBar(); // resets the xpBar to mirror the current xp and level
            UpdateLvTxt();// reset the lv text on startup
        }

        ResetXpBar();
        UpdateLvTxt();
        audioMixer.GetFloat("SFXvolume", out sfxValue);
        audioMixer.GetFloat("BGMvolume", out bgmValue);
        sfxSlider.value = sfxValue;
        bgmSlider.value = bgmValue;
        MusicManager.Play("GameplayMusic");

        //Never Show Tutorial on Continue
        if (!SaveSystem.isContinuing && PlayerPrefs.GetInt("ShowTutorial") == 1 || !SaveSystem.isDailyMode)
        {
            OpenTutorialPanel();
        }
        else
        {
            tutorialPanel.SetActive(false);
        }
    }

    //For Upgrades that generate passive clicks
    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            if (passiveClick > 0)
            {
                totalPassiveClicks += passiveClick;
                passiveXP = totalPassiveClicks * 10;
                AddXp(passiveXP);
                totalPassiveClicks = 0;
            }

            if (autoClickAnimator.speed != 1 * passiveClick)
            {
                autoClickAnimator.speed = 1 * passiveClick;
            }
            
            timer -= interval;
        }

        if (isDailyMode)
        {
            //Daily Timer Stuff Here
        }
    }

    public void OpenUpgradePanel()
    {
        gamePanel.SetActive(false);
        upgradePanel.SetActive(true);
        LeaderBoardPanel.SetActive(false);
        QuestPanel.SetActive(false);
        optionPanel.SetActive(false);
        statPanel.SetActive(false);
        customizationPanel.SetActive(false);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    public void CloseUpgradePanel()
    {
        upgradePanel.SetActive(false);
        gamePanel.SetActive(true);
        Time.timeScale = 1f;
        Cursor.visible = false;
    }
    public void OpenOptionPanel()
    {
        gamePanel.SetActive(false);
        LeaderBoardPanel.SetActive(false);
        QuestPanel.SetActive(false);
        optionPanel.SetActive(true);
        upgradePanel.SetActive(false);
        statPanel.SetActive(false);
        customizationPanel.SetActive(false);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }
    public void CloseOptionPanel()
    {
        optionPanel.SetActive(false);
        gamePanel.SetActive(true);
        Time.timeScale = 1f;
        Cursor.visible = false;
    }
    public void ResumeGame()
    {
        gamePanel.SetActive(true);
        LeaderBoardPanel.SetActive(false);
        QuestPanel.SetActive(false);
        upgradePanel.SetActive(false);
        optionPanel.SetActive(false);
        statPanel.SetActive(false);
        customizationPanel.SetActive(false);
        Time.timeScale = 1f;
    }
    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
        Debug.Log("Quit Game");
    }
    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    public void OpenStatPanel()
    {
        gamePanel.SetActive(false);
        statPanel.SetActive(true);
        upgradePanel.SetActive(false);
        optionPanel.SetActive(false);
        customizationPanel.SetActive(false);
        QuestPanel.SetActive(false);
        LeaderBoardPanel.SetActive(false);
        ShopPanel.SetActive(false);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }
    public void CloseStatPanel()
    {
        statPanel.SetActive(false);
        gamePanel.SetActive(true);
        QuestPanel.SetActive(false);
        LeaderBoardPanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.visible = false;
    }

    //Customization panel
    public void OpenCustomizationPanel()
    {
        gamePanel.SetActive(false);
        LeaderBoardPanel.SetActive(false);
        QuestPanel.SetActive(false);
        customizationPanel.SetActive(true);
        optionPanel.SetActive(false);
        statPanel.SetActive(false);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    public void CloseCustomizationPanel()
    {
        customizationPanel.SetActive(false);
        gamePanel.SetActive(true);
        Time.timeScale = 1f;
        Cursor.visible = false;
    }

    public void OpenTutorialPanel()
    {
        tutorialPanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    public void CloseTutorialPanel()
    {
        tutorialPanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.visible = false;
    }
    public void OpenQuestPanel()
    {
        gamePanel.SetActive(false);
        QuestPanel.SetActive(true);
        upgradePanel.SetActive(false);
        customizationPanel.SetActive(false);
        LeaderBoardPanel.SetActive(false);
        optionPanel.SetActive(false);
        statPanel.SetActive(false);
        ShopPanel.SetActive(false);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    public void CloseQuestPanel()
    {
        QuestPanel.SetActive(false);
        statPanel.SetActive(false);
        LeaderBoardPanel.SetActive(false);
        gamePanel.SetActive(true);
        Time.timeScale = 1f;
        Cursor.visible = false;
    }
    public void OpenLeaderBoardPanel()
    {
        gamePanel.SetActive(false);
        QuestPanel.SetActive(false);
        upgradePanel.SetActive(false);
        customizationPanel.SetActive(false);
        LeaderBoardPanel.SetActive(true);
        optionPanel.SetActive(false);
        statPanel.SetActive(false);
        ShopPanel.SetActive(false);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    public void CloseLeaderBoardPanel()
    {
        LeaderBoardPanel.SetActive(false);
        statPanel.SetActive(false);
        QuestPanel.SetActive(false);
        gamePanel.SetActive(true);
        Time.timeScale = 1f;
        Cursor.visible = false;
    }

    public void OpenShopPanel()
    {
        QuestPanel.SetActive(false);
        statPanel.SetActive(false);
        LeaderBoardPanel.SetActive(false);
        ShopPanel.SetActive(true);
    }

    public void OpenExtraPanel()
    {
        ExtraPanel.SetActive(true);
        QuestPanel.SetActive(true);
        gamePanel.SetActive(false);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    public void CloseExtraPanel()
    {
        ExtraPanel.SetActive(false);
        QuestPanel.SetActive(false);
        LeaderBoardPanel.SetActive(false);
        statPanel.SetActive(false);
        ShopPanel.SetActive(false);
        gamePanel.SetActive(true);
        Time.timeScale = 1f;
        Cursor.visible = false;
    }

    public void OpenChallengeOverPanel()
    {
        ChallengeOverPanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    public void SaveGame()
    {
        //Can't Save in Daily Mode
        if (isDailyMode) return;

        var data = SaveSystem.playerData;
        data.level = level;
        data.xp = xp;
        data.levelXp = levelXp;
        data.clickingXp = xpPerClick;
        data.skillPoints = skillPoints;
        data.previousLevelUpXp = previousLevelUpXp;
        data.passiveClicks = passiveClick;
        data.totalClicks = totalClicks;
        data.upgradesBought = upgradesOwned;
        data.upgrades.Clear();
        foreach (var button in FindObjectsByType<UpgradeButton>(FindObjectsInactive.Include))
        {
            data.upgrades.Add(button.upgradeId + ":" + button.upgradesOwned);
        }
        if (AchievementManager.Instance != null)
        {
            data.achievements = AchievementManager.Instance.GetUnlocked();
        }
        if (QuestManager.Instance != null)
        {
            data.quests = QuestManager.Instance.GetSaveData();
        }
        var customization = FindAnyObjectByType<Customization>(FindObjectsInactive.Include);
        if (customization != null)
        {
            data.custimization = customization.OptionSelected;
        }
        SaveSystem.saveData();
        Debug.Log("Game saved");
    }

    public void AddClick(int i)
    {
        totalClicks += i;
        GameEvents.TriggerEvent(EventType.TotalClicks, totalClicks);
        AddXp(xpPerClick);
        Debug.Log($"You have clicked {totalClicks} times"); //turn this into a UI element later
    }

    public void AddXp(int i)
    {
        xp += i;

        //Record dailyXp gained in Daily Mode
        if (isDailyMode)
        {
            dailyXP += i;
        }

        LevelUp();
        ResetXpBar();//resets the xp bar to mirror the current xp and level
        Debug.Log($"You have {xp} XP"); //turn into UI element later
        ResetXpBar();
    }

    public void LevelUp()
    {
        if (xp >= levelXp && level < 20) // Will have to change depending on how many upgrades
        {
            level++;
            skillPoints++;
            GameEvents.TriggerEvent(EventType.TotalLevel, level);
            previousLevelUpXp = levelXp; //resets the bar once the player levels up so it doesn't reset to 0
            UpdateLvTxt();// to update the level text
            Debug.Log($"Skill Points: {skillPoints}"); //Quick Skillpoint Log
            if (level < 20)
            {
                levelXp += levelXp + 100; //makes each level take double the xp of the previous one
                Debug.Log($"You are level {level}, you need {levelXp} XP to get to the next level"); //turn into UI element later
                ResetXpBar();

            }
            else
            {
                Debug.Log("Congrats, you have reached the max level of 20, you still earn xp but no more levels"); //turn into UI element later?
            }
        }
    }
    public void ResetXpBar() // function to reset the xp bar to the correct value based on the current xp and levelXp
    {
        if (xpBar == null) return;

        if (level >= 20) // once the player hits the max level. the bar just gets maxes out
        {
            xpBar.minValue = 0;
            xpBar.maxValue = 1;
            xpBar.value = 1;
            return;
        }
        xpBar.maxValue = levelXp;
        xpBar.minValue = previousLevelUpXp;
        xpBar.value = xp;

    }
    private void UpdateLvTxt() // function to update the levelUpText
    {
        if (lvTxt == null)
        {
            return;
        }
        lvTxt.text = "Level: " + level;
    }
    private void LoadGame(PlayerData data)
    {
        level = data.level;
        xp = data.xp;
        previousLevelUpXp = data.previousLevelUpXp;
        xpPerClick = data.clickingXp;
        skillPoints = data.skillPoints;
        passiveClick = data.passiveClicks;
        autoClickSword.SetActive(passiveClick > 0); // will only load the AutoClickSword when passiveClickes is greater then 0
        totalClicks = data.totalClicks;
        levelXp = data.levelXp;
        upgradesOwned = data.upgradesBought;
        foreach (var button in FindObjectsByType<UpgradeButton>(FindObjectsInactive.Include))
        {
            foreach (string savedUpgrade in data.upgrades)
            {
                string[] nameAndAmount = savedUpgrade.Split(':');
                if (nameAndAmount[0] == button.upgradeId)
                {
                    button.RestoreUpgrades(int.Parse(nameAndAmount[1]));
                }
            }
        }
        if (AchievementManager.Instance != null)
        {
            AchievementManager.Instance.RestoreUnlocked(data.achievements);
        }
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.Initialize(data.quests, new Dictionary<EventType, int> {
                { EventType.TotalLevel, data.level },
                { EventType.TotalClicks, data.totalClicks },
                { EventType.TotalUpgrades, data.upgradesBought }
            });
        }
        var customization = FindAnyObjectByType<Customization>(FindObjectsInactive.Include);
        if (customization != null)
        {
            customization.LoadSelectedOption();
        }
    }


    public void SfxVolume(float volume)
    {
        if (volume == -25)
        {
            audioMixer.SetFloat("SFXvolume", -80);
        }
        else
        {
            audioMixer.SetFloat("SFXvolume", volume);
        }
    }

    public void BgmVolume(float volume)
    {
        if (volume == -35)
        {
            audioMixer.SetFloat("BGMvolume", -80);
        }
        else
        {
            audioMixer.SetFloat("BGMvolume", volume);
        }
    }
    public void PassiveSword()
    {
        autoClickSword.SetActive(true);
    }

    //Activates after daily timer hits 0
    public void DailyModeEnd()   //changed it from private to public
    {
        //adding a Debug.log to check to see if the double xp worked before
        Debug.Log($"Before the challenge {SaveSystem.playerData.xp}");
        isDailyMode = false;
        SaveSystem.isDailyMode = false;

        //Load Latest Save so nothing is overwritten
        SaveSystem.LoadPlayerData();
        var data = SaveSystem.playerData;

        //Add xp bonus to main game
        int doubledXp = dailyXP * 2;
        //adding a Debug.log to check to see if the double xp worked after
        Debug.Log($"DailyChallenge has ended. Exp earn in the challenge = {dailyXP} applying the double = {doubledXp}.");
        dailyXP = 0;
        data.xp += doubledXp;

        //increase level and skillpoints if doubledxp levels main game up
        while (data.xp >= data.levelXp && data.level < 20)
        {
            data.level++;
            data.skillPoints++;
            data.previousLevelUpXp = data.levelXp;

            if (data.level < 20)
            {
                data.levelXp += data.levelXp + 100;
            }
        }
        //Save and Return to main menu
        Debug.Log($"XP After Challenge: {SaveSystem.playerData.xp} ");
        SaveSystem.saveData();
        Time.timeScale = 1f;
        OpenChallengeOverPanel();
    }
    public void OpenChallenge()
    {
        SaveSystem.isDailyMode = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene("CountDownChallenge");
    }
}
