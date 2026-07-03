using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int targetKills = 12;
    [SerializeField] private int[] levelRequiredExperience = { 0, 30, 75, 140, 230, 350 };
    [SerializeField] private int[] zoneRequiredLevels = { 1, 2, 3, 5 };

    private int killCount;
    private int experience;
    private int gold;
    private int level = 1;
    private string message = "1구역에서 사냥을 시작하세요.";
    private float messageUntilTime;

    public int KillCount => killCount;
    public int TargetKills => targetKills;
    public int Experience => experience;
    public int Gold => gold;
    public int Level => level;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public bool CanHuntZone(int zoneNumber)
    {
        int index = Mathf.Clamp(zoneNumber - 1, 0, zoneRequiredLevels.Length - 1);
        return level >= zoneRequiredLevels[index];
    }

    public int GetRequiredLevelForZone(int zoneNumber)
    {
        int index = Mathf.Clamp(zoneNumber - 1, 0, zoneRequiredLevels.Length - 1);
        return zoneRequiredLevels[index];
    }

    public void AddMonsterReward(int rewardExperience, int rewardGold, int zoneNumber)
    {
        killCount++;
        experience += rewardExperience;
        gold += rewardGold;

        int oldLevel = level;
        RecalculateLevel();

        if (level > oldLevel)
        {
            ShowMessage($"레벨 {level} 달성! 새로운 구역을 확인하세요.");
        }
        else
        {
            ShowMessage($"{zoneNumber}구역 몬스터 처치! 경험치 +{rewardExperience}, 골드 +{rewardGold}");
        }
    }

    public void ShowLockedZoneMessage(int zoneNumber)
    {
        ShowMessage($"{zoneNumber}구역은 레벨 {GetRequiredLevelForZone(zoneNumber)}부터 사냥할 수 있습니다.");
    }

    private void RecalculateLevel()
    {
        int newLevel = 1;
        for (int i = 0; i < levelRequiredExperience.Length; i++)
        {
            if (experience >= levelRequiredExperience[i])
            {
                newLevel = i + 1;
            }
        }

        level = newLevel;
    }

    private void ShowMessage(string newMessage)
    {
        message = newMessage;
        messageUntilTime = Time.time + 3f;
    }

    private int GetNextLevelExperience()
    {
        int index = level;
        if (index >= levelRequiredExperience.Length)
        {
            return levelRequiredExperience[levelRequiredExperience.Length - 1];
        }

        return levelRequiredExperience[index];
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(16f, 16f, 340f, 166f), string.Empty);
        GUI.Label(new Rect(32f, 30f, 300f, 24f), $"레벨: {level}");
        GUI.Label(new Rect(32f, 54f, 300f, 24f), $"경험치: {experience} / {GetNextLevelExperience()}");
        GUI.Label(new Rect(32f, 78f, 300f, 24f), $"골드: {gold}");
        GUI.Label(new Rect(32f, 102f, 300f, 24f), $"몬스터 처치: {killCount} / {targetKills}");
        GUI.Label(new Rect(32f, 126f, 300f, 24f), "이동: WASD / 방향키  공격: Space");
        GUI.Label(new Rect(32f, 150f, 300f, 24f), $"해금 구역: {GetUnlockedZoneText()}");

        if (Time.time < messageUntilTime)
        {
            GUI.Box(new Rect(Screen.width * 0.5f - 220f, 24f, 440f, 44f), message);
        }

        if (killCount >= targetKills)
        {
            GUI.Box(new Rect(Screen.width * 0.5f - 160f, 76f, 320f, 44f), "MVP 목표 달성!");
        }
    }

    private string GetUnlockedZoneText()
    {
        int highestZone = 1;
        for (int zone = 1; zone <= zoneRequiredLevels.Length; zone++)
        {
            if (CanHuntZone(zone))
            {
                highestZone = zone;
            }
        }

        return $"1 ~ {highestZone}";
    }
}
