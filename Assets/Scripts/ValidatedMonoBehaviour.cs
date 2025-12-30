using UnityEngine;

/// <summary>
/// 提供组件引用验证功能的MonoBehaviour基类
/// </summary>
public class ValidatedMonoBehaviour : MonoBehaviour
{
    /// <summary>
    /// 在编辑器中修改属性时调用，用于验证组件引用
    /// </summary>
    protected virtual void OnValidate()
    {
    }
    
    /// <summary>
    /// 在对象初始化时调用，负责验证组件引用
    /// </summary>
    protected virtual void Awake()
    {
        ValidateReferences();
    }

    /// <summary>
    /// 验证组件引用的方法，子类可重写此方法实现具体的验证逻辑
    /// </summary>
    protected virtual void ValidateReferences()
    {
    }
}