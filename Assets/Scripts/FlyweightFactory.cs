using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Flyweight
{
    /// <summary>
    /// 享元模式工厂类，用于管理不同类型的享元对象池
    /// </summary>
    public class FlyweightFactory : MonoBehaviour
    {
        [SerializeField] private bool collectionCheck = true;
        [SerializeField] private int defaultCapacity = 10;
        [SerializeField] private int maxPoolSize = 100;
        
        private static FlyweightFactory instance;
        private readonly Dictionary<FlyweightType, IObjectPool<Flyweight>> pools = new();

        /// <summary>
        /// 初始化单例模式，确保场景中只有一个享元工厂实例
        /// </summary>
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 从对象池中获取一个享元对象
        /// </summary>
        /// <param name="s">享元设置对象，包含创建和管理享元的配置</param>
        /// <returns>从池中获取的享元对象实例</returns>
        public static Flyweight Spawn(FlyweightSettings s) => instance.GetPoolFor(s).Get();
        
        /// <summary>
        /// 将享元对象返回到对象池中
        /// </summary>
        /// <param name="f">需要归还到池中的享元对象</param>
        public static void ReturnToPool(Flyweight f) => instance.GetPoolFor(f.settings).Release(f);

        /// <summary>
        /// 根据设置获取对应的对象池，如果不存在则创建新的对象池
        /// </summary>
        /// <param name="settings">享元设置对象，用于确定对象池类型和配置</param>
        /// <returns>对应类型的享元对象池</returns>
        private IObjectPool<Flyweight> GetPoolFor(FlyweightSettings settings)
        {
            IObjectPool<Flyweight> pool;
            
            if (pools.TryGetValue(settings.type, out pool))
                return pool;

            // 创建新的对象池并配置相关回调函数
            pool = new ObjectPool<Flyweight>(
                settings.Create,
                settings.OnGet,
                settings.OnRelease,
                settings.OnDestroyPoolObject,
                collectionCheck,
                defaultCapacity,
                maxPoolSize
            );
            pools.Add(settings.type, pool);
            return pool;
        }
    }
}