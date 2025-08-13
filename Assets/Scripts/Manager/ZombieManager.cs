using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // 引入UI命名空间
using TMPro;

public enum SpawnState
{
    NotStart,
    Spawning,
    End
}
public class ZombieManager : MonoBehaviour
{
    public static ZombieManager Instance { get; private set; }

    public SpawnState spawnState = SpawnState.NotStart;
    public TextMeshProUGUI levelText; // 拖拽你的TMP文本组件到这里

    public Transform[] spawnPointList;
    public GameObject zombiePrefab;

    public List<Zombie> zombieList = new List<Zombie>();


    // 进度条相关
    public Image progressImage; // 拖拽你的Image组件到这里
    private float minWidth = 0.7f;
    private float maxWidth = 143.5f;
    private int totalZombieCount = 25; // 总共要刷新的僵尸数量（5+10+10）

    private int spawnedZombieCount = 0;
    public List<LevelConfig> levelConfigs = new List<LevelConfig>();
    public int currentLevel = 0;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        //StartSpawn();
        SetProgress(0f);
        UpdateLevelText();
    }

    private void Update()
    {
        if (spawnState == SpawnState.End && zombieList.Count == 0)
        {
            GameManager.Instance.GameEndSuccess();
        }
    }
    private void UpdateLevelText()
    {
        if (levelText != null)
            levelText.text = $"当前：第{currentLevel + 1}关";
    }

    public void StartSpawn()
    {
        spawnState = SpawnState.Spawning;
        spawnedZombieCount = 0;
        totalZombieCount = GetTotalZombieCountForLevel(currentLevel); // 这里赋值
        SetProgress(0f);
        StartCoroutine(SpawnZombie());
    }

    public void Pause()
    {
        spawnState = SpawnState.End;
        foreach (Zombie zombie in zombieList)
        {
            zombie.TransitionToPause();
        }
    }

    IEnumerator SpawnZombie()
    {
        LevelConfig level = levelConfigs[currentLevel];
        foreach (var wave in level.waves)
        {
            for (int i = 0; i < wave.zombieCount; i++)
            {
                SpawnARandomZombie();
                yield return new WaitForSeconds(wave.spawnInterval);
            }
            yield return new WaitForSeconds(1);
        }
        //打印
        Debug.Log($"Level {currentLevel + 1} completed with {spawnedZombieCount} zombies spawned.");
        spawnState = SpawnState.End;
    }
    private void SpawnARandomZombie()
    {
        if (spawnState == SpawnState.Spawning)
        {
            int index = Random.Range(0, spawnPointList.Length);
            GameObject go = GameObject.Instantiate(zombiePrefab, spawnPointList[index].position, Quaternion.identity);

            zombieList.Add(go.GetComponent<Zombie>());

            go.GetComponent<SpriteRenderer>().sortingOrder = spawnPointList[index].GetComponent<SpriteRenderer>().sortingOrder;

            // 进度条更新
            spawnedZombieCount++;
            SetProgress((float)spawnedZombieCount / totalZombieCount);
        }
    }

    public void RemoveZombie(Zombie zombie)
    {
        zombieList.Remove(zombie);
    }

    private void SetProgress(float progress)
    {
        float totalWidth = maxWidth - minWidth;
        float avgWidth = totalWidth / totalZombieCount; // 每个僵尸占用的平均宽度

        float newWidth = minWidth + avgWidth * spawnedZombieCount; // 计算新的宽度
        Debug.Log($"Progress: {progress}, New Width: {newWidth}");

        // 只修改右边（前提是锚点都在左侧）
        var rt = progressImage.rectTransform;
        var size = rt.sizeDelta;
        size.x = Mathf.Abs(newWidth); // 保证宽度为正
        rt.sizeDelta = size;
    }
    public void NextLevel()
    {
        currentLevel++;
        UpdateLevelText();
        if (currentLevel < levelConfigs.Count)
        {
            StartSpawn();
            GameManager.Instance.GameStart();
        }
        else
        {
        }
    }
    public void PlayAgain()
    {
        for (int i = zombieList.Count - 1; i >= 0; i--)
        {
            zombieList[i].removeSelf();
            RemoveZombie(zombieList[i]);
            spawnedZombieCount = 0; // 重置已生成的僵尸数量

        }
        GameManager.Instance.GameStart();
    }

    private int GetTotalZombieCountForLevel(int levelIndex)
    {
        int count = 0;
        if (levelIndex >= 0 && levelIndex < levelConfigs.Count)
        {
            foreach (var wave in levelConfigs[levelIndex].waves)
            {
                count += wave.zombieCount;
            }
        }
        return count;
    }

}
