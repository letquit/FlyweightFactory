using System;
using System.Collections;
using UnityEngine;

namespace Flyweight
{
    /// <summary>
    /// 享元模式实现类，用于管理具有内在状态的游戏对象组件
    /// 享元模式通过共享对象来减少内存使用，将对象的状态分为内在状态（共享）和外在状态（可变）
    /// </summary>
    public class Flyweight : MonoBehaviour
    {
        /// <summary>
        /// 享元设置对象，存储内在状态
        /// 内在状态是对象共享的、不变的状态信息，存储在此设置对象中
        /// </summary>
        public FlyweightSettings settings; // Intrinsic state
    }
}