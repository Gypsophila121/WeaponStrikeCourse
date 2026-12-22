using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public enum WeaponState
    {
        Ready,
        Fiying
    }
    #region 配置
    [SerializeField] private float readyBobAmount = 0.5f;
    [SerializeField] private float readyBobspeed = 1f;
    [SerializeField] private float demoFlyspeed = 20f;
    #endregion

    #region 私有变量数据
    [SerializeField] private WeaponState _state= WeaponState.Ready;
    private float flySpeed;
    private Vector3 _readyPosition;
    #endregion

    #region 只读属性
    public WeaponState State=> _state;
    #endregion

    private void Update()
    {
        if (_state == WeaponState.Ready && Input.GetMouseButtonDown(0))
        {
            //发射武器
            Launch(demoFlyspeed);
        }
        switch (_state)
        {
            case WeaponState.Ready:
                //武器上下浮动效果
                UpdateReadyMotion();
                break;
            case WeaponState.Fiying:
                //武器前进移动效果
                UpdateFlyingMotion();
                break;
        }
    }

    public void SetReadyPosition(Vector3 pos)
    {
        _readyPosition = pos;
        transform.position = _readyPosition;
    }
   public void Launch(float speed)
    {
        _state = WeaponState.Fiying;
        flySpeed = speed;
    }
    public void UpdateReadyMotion()
    {
        float bob = Mathf.Sin(Time.time * readyBobspeed) * readyBobAmount;
        transform.position = _readyPosition + new Vector3(0,bob,0);
    }
    public void UpdateFlyingMotion()
    {
        transform.position+=Vector3.up * flySpeed * Time.deltaTime; 
    }
}
