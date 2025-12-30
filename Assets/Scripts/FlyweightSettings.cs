using UnityEngine;

namespace Flyweight
{
    /// <summary>
    /// 享元模式设置类，用于配置享元对象的类型和预制体
    /// </summary>
    [CreateAssetMenu(menuName = "Flyweight/Flyweight Settings")]
    public class FlyweightSettings : ScriptableObject
    {
        /// <summary>
        /// 享元对象的类型
        /// </summary>
        public FlyweightType type;
        
        /// <summary>
        /// 享元对象的预制体
        /// </summary>
        public GameObject prefab;

        /// <summary>
        /// 创建享元对象实例
        /// </summary>
        /// <returns>创建的享元对象实例</returns>
        public virtual Flyweight Create()
        {
            var go = Instantiate(prefab);
            go.SetActive(false);
            go.name = prefab.name;
            
            var flyweight = go.AddComponent<Flyweight>();
            flyweight.settings = this;
            
            return flyweight;
        }
        
        /// <summary>
        /// 当获取享元对象时调用，激活游戏对象
        /// </summary>
        /// <param name="f">要激活的享元对象</param>
        public virtual void OnGet(Flyweight f) => f.gameObject.SetActive(true);
        
        /// <summary>
        /// 当释放享元对象时调用，禁用游戏对象
        /// </summary>
        /// <param name="f">要禁用的享元对象</param>
        public virtual void OnRelease(Flyweight f) => f.gameObject.SetActive(false);
        
        /// <summary>
        /// 当销毁池中的对象时调用，销毁游戏对象
        /// </summary>
        /// <param name="f">要销毁的享元对象</param>
        public virtual void OnDestroyPoolObject(Flyweight f) => Destroy(f.gameObject);
    }
    
    /// <summary>
    /// 享元对象类型枚举
    /// </summary>
    public enum FlyweightType { Fire, Ice }
}