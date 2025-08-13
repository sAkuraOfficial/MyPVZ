using System.Collections;
using System.Collections.Generic;
using UImGui;
using UnityEngine;

public class Cell : MonoBehaviour
{
    public Plant currentPlant;

    private void OnMouseDown()
    {
        HandManager.Instance.OnCellClick(this);
    }

    public bool AddPlant(Plant plant)
    {
        if (GameCheat.allowRepeatPlant == false && currentPlant != null) return false;//若植物上已经有植物且不允许重复种植，则返回失败
        //若植物上没有植物、或启用了重复种植，则添加植物
        currentPlant = plant;
        currentPlant.transform.position = transform.position;
        plant.TransitionToEnable();
        return true;
    }

}
