using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UImGui;

public class Sun : MonoBehaviour
{
    public float moveDuration = 1;
    public int point = 50;

    private bool _autoPicked = false; // 防止多次自动采集
    private float _autoPickTimer = 0f; // 采集计时器

    public void LinearTo(Vector3 targetPos)
    {
        transform.DOMove(targetPos, moveDuration);
    }
    public void JumpTo(Vector3 targetPos)
    {
        targetPos.z = -1;
        Vector3 centerPos = (transform.position + targetPos) / 2;
        float distance = Vector3.Distance(transform.position, targetPos);

        centerPos.y += (distance / 2);

        transform.DOPath(new Vector3[] { transform.position, centerPos, targetPos },
            moveDuration, PathType.CatmullRom).SetEase(Ease.OutQuad);
    }

    void OnMouseDown()
    {
        PickSun();
    }

    void Update()
    {
        // 自动采集阳光，延迟1秒
        if (GameCheat.auto_pick_sun && !_autoPicked)
        {
            _autoPickTimer += Time.deltaTime;
            if (_autoPickTimer >= 1f)
            {
                PickSun();
            }
        }
    }

    private void PickSun()
    {
        // 防止多次触发
        if (_autoPicked) return;
        _autoPicked = true;

        transform.DOMove(SunManager.Instance.GetSunPointTextPosition(), moveDuration)
            .SetEase(Ease.OutQuad)
            .OnComplete(
            () =>
            {
                Destroy(this.gameObject);
                SunManager.Instance.AddSun(point);
            }
            );
    }
}