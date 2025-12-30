using System.Collections.Generic;
using Flyweight;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityUtils;

/// <summary>
/// 英雄角色类，继承自ValidatedMonoBehaviour并实现IEntity接口
/// 负责处理英雄的基本功能，包括音效播放和投射物发射
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class Hero : ValidatedMonoBehaviour, IEntity
{
    /// <summary>
    /// 音效源组件，用于播放英雄相关的音效
    /// </summary>
    [SerializeField, Self] public AudioSource audioSource;
    
    /// <summary>
    /// 获取音效源组件的只读属性
    /// </summary>
    public AudioSource AudioSource => audioSource;

    /// <summary>
    /// 投射物设置列表，包含不同类型的投射物配置
    /// </summary>
    public List<ProjectileSettings> projectiles;

    /// <summary>
    /// Unity更新方法，每帧调用一次
    /// 处理键盘输入并根据按键发射相应的投射物
    /// </summary>
    private void Update()
    {
        // 检测数字键1按下事件，发射第一种投射物
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            var flyweight = FlyweightFactory.Spawn(projectiles[0]);
            flyweight.transform.position = transform.position.Add(y: 1f);
            flyweight.transform.rotation = transform.rotation;
        }
        
        // 检测数字键2按下事件，发射第二种投射物
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            var flyweight = FlyweightFactory.Spawn(projectiles[1]);
            flyweight.transform.position = transform.position.Add(y: 1f);
            flyweight.transform.rotation = transform.rotation;
        }
    }
}