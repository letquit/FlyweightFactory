using UnityEngine;

/// <summary>
/// 表示具有音频源功能的实体接口
/// </summary>
public interface IEntity
{
    /// <summary>
    /// 获取实体的音频源组件
    /// </summary>
    AudioSource AudioSource { get; }
}