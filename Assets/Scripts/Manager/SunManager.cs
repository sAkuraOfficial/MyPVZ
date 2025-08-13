using System.Collections;
using System.Collections.Generic;
using TMPro;
using UImGui;
using UnityEngine;

public class SunManager : MonoBehaviour
{
    public static SunManager Instance { get; private set; }
    [SerializeField]
    public int sunPoint;
    public int SunPoint
    {
        get { return sunPoint; }
    }
    public TextMeshProUGUI sunPointText;
    private Vector3 sunPointTextPosition;
    public float produceTime;
    private float produceTimer;
    public GameObject sunPrefab;
    public Transform sunListObject;
    private float defaultProduceTime; // 保存初始CD
    private bool isStartProduce = false;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        UpdateSunPointText();
        CalcSunPointTextPosition();
        defaultProduceTime = produceTime; // 保存初始CD
        //StartProduce();
    }

    private void Update()
    {
        if (GameCheat.short_sun_cd)
        {
            produceTime = 0.05f;
        }
        else
        {
            produceTime = defaultProduceTime;
        }
        if (isStartProduce)
        {
            ProduceSun();
        }
    }
    public void StartProduce()
    {
        isStartProduce = true;
    }
    public void StopProduce()
    {
        isStartProduce = false;
    }

    private void UpdateSunPointText()
    {
        sunPointText.text = SunPoint.ToString();
    }

    public void SubSun(int point)
    {
        sunPoint -= point;
        UpdateSunPointText();
    }
    public void AddSun(int point)
    {
        sunPoint += point;
        UpdateSunPointText();
    }

    public Vector3 GetSunPointTextPosition()
    {
        return sunPointTextPosition;
    }

    private void CalcSunPointTextPosition()
    {
        Vector3 position= Camera.main.ScreenToWorldPoint(sunPointText.transform.position);
        position.z = 0;
        sunPointTextPosition = position;
    }
    void ProduceSun()
    {
        produceTimer += Time.deltaTime;
        if (produceTimer > produceTime)
        {
            produceTimer = 0;
            Vector3 position = new Vector3(Random.Range(-5, 6.5f), 6.2f, -1);
            //GameObject go = GameObject.Instantiate(sunPrefab,position,Quaternion.identity);
            GameObject go = GameObject.Instantiate(sunPrefab, position, Quaternion.identity, sunListObject);


            position.y = Random.Range(-4, 3f);
            go.GetComponent<Sun>().LinearTo(position);
        }
    }
}
