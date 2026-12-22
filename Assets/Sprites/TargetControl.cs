using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetControl : MonoBehaviour
{
    #region 变量与常量
    private const float TargetRadiusRatio = 300f / 350f; //目标半径与目标图片高度的比例
    private SpriteRenderer _targetSprite; //目标图片
    private float _targetRadius=1.5f; //目标半径
    [SerializeField] float _currentRotationspeed = 80f; //当前旋转速度

    private bool isRotation=true;
    #endregion

    #region 属性
    public float TargetRadius=> _targetRadius; //目标半径的只读
    #endregion
    private void Awake()
    {
        _targetSprite = GetComponentInChildren<SpriteRenderer>();
        UpdateTargetRadius(); //初始化目标半径
    }
    private void Update()
    {
        if (isRotation)
        {
            transform.Rotate(0, 0, _currentRotationspeed * Time.deltaTime); //目标旋转
        }
    }
    public void  UpdateTargetRadius()
    {
        //target的半径 = 整张sprite的高度 * sprite中target与整张sprite的比例 * 当前target的缩放比例
        _targetRadius=_targetSprite.sprite.bounds.size.y * TargetRadiusRatio*Mathf.Abs(_targetSprite.transform.localScale.y); //更新目标半径
    }
    public void ResetTarget() //重置目标角度
    {
        isRotation = true;
        transform.rotation = Quaternion.identity; 
    }
}
