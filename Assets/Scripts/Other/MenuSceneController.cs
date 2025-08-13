using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSceneController : MonoBehaviour
{
    public GameObject thanksObject;
    public GameObject thanksPanel;

    private void Start()
    {
    }

    public void OnAdventureButtonClick()
    {
        AudioManager.Instance.PlayClip(Config.btn_click);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void OnThanksButtonClick()
    {
        thanksPanel.SetActive(true);
        thanksObject.SetActive(true);
    }

    // 关闭感谢信的方法
    public void OnThanksPanelClick()
    {
        thanksPanel.SetActive(false);
        thanksObject.SetActive(false);
    }

    public void ExitGame()
    {
        //关闭程序
        Application.Quit();
#if UNITY_EDITOR
        //退出编辑器模式
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
