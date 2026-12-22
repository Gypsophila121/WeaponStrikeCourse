using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraAdapt : MonoBehaviour
{
    #region 配置
    // 序列化字段，用于在Unity编辑器中设置基准正交大小 即Size
    [SerializeField] private float baseOrthoSize = 5.4f; //基准值
    // 序列化字段，用于在Unity编辑器中设置基础宽高比
    [SerializeField] private float baseAspect = 9f / 16f; //基础比例
    // 序列化字段，用于在Unity编辑器中设置背景渲染器
    [SerializeField] private SpriteRenderer backgroundRenderer;

    private Camera _cam; // 摄像机组件引用
    private float _lasrAspect = -1f; //记录上一个比例，用于检测屏幕比例是否发生变化
    #endregion

    private void Awake()
    {
        // 获取或添加Camera组件
        _cam = GetComponent<Camera>();
        // 刷新摄像机设置，使用当前屏幕比例
        Refresh(_cam.aspect);//开始刷新屏幕比例；
    }

    private void Update()
    {
        // 获取当前屏幕比例
        float currentAspect = _cam.aspect;
        // 检查当前比例是否与上一次记录的比例不同
        if (!Mathf.Approximately(currentAspect, _lasrAspect)) //比较两个值的大小 如果差值处于较小值则返回true
        {
            // 如果比例发生变化，刷新设置
            Refresh(currentAspect);
        }
    }
    private void Refresh(float currentAspect)
    {
        // 更新记录的屏幕比例
        _lasrAspect = currentAspect;
        // 设置摄像机
        AdjustCamera(currentAspect);
        //设置背景尺寸
        ScaleBackground(currentAspect);
    }


    //orthographicSize  代表的Camera中Orthographic模式的Size
    private void AdjustCamera(float currentAspect)
    {
        // 如果当前屏幕比例小于基础比例，调整摄像机正交大小
        if (currentAspect < baseAspect)
        {
            // 根据比例调整摄像机正交大小
            _cam.orthographicSize = baseOrthoSize * (baseAspect / currentAspect);
        }
        else
        {
            // 保持基准正交大小
            _cam.orthographicSize = baseOrthoSize;
        }
    }

    private void ScaleBackground(float currentAspect)
    {
        // 计算摄像机视口的高度
        float camHeight = _cam.orthographicSize * 2f;
        // 计算摄像机视口的宽度
        float camWidth = camHeight * currentAspect;

        // 获取背景精灵的原始尺寸
        Vector2 spriteSize = backgroundRenderer.sprite.bounds.size;

        // 计算缩放比例，确保背景能完全覆盖摄像机视口
        float scale = Mathf.Max(camHeight / spriteSize.y, camWidth / spriteSize.x);

        // 应用缩放
        backgroundRenderer.transform.localScale = new Vector3(scale, scale, 1f);
    }
}
