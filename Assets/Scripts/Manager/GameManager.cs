using DG.Tweening;
using ImGuiNET;
using UnityEngine;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PrepareUI prepareUI;
    public CardListUI cardListUI;
    public GameObject failUI;
    public GameObject winUI;
    public GameObject plantListObject;
    public GameObject sunListObject;

    //所有关卡通关UI
    public GameObject winLastUI;
    //菜单UI
    public GameObject menuUIObject;

    private bool isGameEnd = false;


    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        //初始化UI为不显示
        failUI.SetActive(false);
        winUI.SetActive(false);
        winLastUI.SetActive(false);
        menuUIObject.SetActive(false);
        GameStart();
    }
  
    public void GameStart()
    {
        ZombieManager.Instance.spawnState = SpawnState.NotStart;
        winUI.SetActive(false);
        //删除plantListObject下的所有植物
        foreach (Transform child in plantListObject.transform)
        {
            Destroy(child.gameObject);
        }
        //删除sunListObject下的所有阳光
        foreach (Transform child in sunListObject.transform)
        {
            Destroy(child.gameObject);
        }

        SunManager.Instance.SubSun(SunManager.Instance.SunPoint);
        SunManager.Instance.AddSun(506);

        //移动摄像机，看一眼僵尸
        Vector3 currentPositon = Camera.main.transform.position;
        Camera.main.transform.DOPath(
            new Vector3[] { currentPositon, new Vector3(5, 0, -10), currentPositon },
            3, PathType.Linear).OnComplete(OnCameraMoveComplete);


        isGameEnd = false;
        cardListUI.EnableCardList();
        SunManager.Instance.StartProduce();
        ZombieManager.Instance.spawnState = SpawnState.Spawning;
    }
    public void GameEndFail()
    {
        //关闭僵尸、阳光、卡牌
        if (isGameEnd == true) return;
        isGameEnd = true;
        failUI.SetActive(true);
        ZombieManager.Instance.Pause();
        cardListUI.DisableCardList();
        SunManager.Instance.StopProduce();

        AudioManager.Instance.PlayClip(Config.lose_music);
    }
    public void GameEndSuccess()
    {
        //关闭僵尸、阳光、卡牌
        //显示胜利界面
        if (isGameEnd == true) return;
        isGameEnd = true;

        //判断是不是最后一局
        if (ZombieManager.Instance.currentLevel >= ZombieManager.Instance.levelConfigs.Count - 1)
        {
            ShowWinLastUI();
            return;
        }
        else
        {
            winUI.SetActive(true);
        }
        cardListUI.DisableCardList();
        SunManager.Instance.StopProduce();
        AudioManager.Instance.PlayClip(Config.win_music);
    }
    void OnCameraMoveComplete()
    {
        prepareUI.Show(OnPrepreUIComplete);
    }
    void OnPrepreUIComplete()
    {
        SunManager.Instance.StartProduce();
        ZombieManager.Instance.StartSpawn();
        cardListUI.ShowCardList();
        AudioManager.Instance.PlayBgm(Config.bgm1);
    }

    public void GoToMainSence()
    {
        //回到主菜单场景
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

   public void PlayAgain()
    {
        isGameEnd = false;
        failUI.SetActive(false);
        ZombieManager.Instance.PlayAgain();
    }

    public void ShowWinLastUI()
    {
        //显示所有关卡通关UI
        winLastUI.SetActive(true);
    }
    
    public void ShowMenu()
    {
        //显示菜单UI
        menuUIObject.SetActive(true);
    }

    public void HideMenu()
    {
        menuUIObject.SetActive(false);
    }

    public void AddFont(ImGuiIOPtr io)
    {
        string fontPath = "C:\\WINDOWS\\Fonts\\msyh.ttc";
        io.Fonts.AddFontFromFileTTF(fontPath, 22, null, io.Fonts.GetGlyphRangesChineseFull());
    }
}
