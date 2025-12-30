using UnityEngine;

namespace Flyweight
{
    /// <summary>
    /// 子弹设置脚本对象，用于存储子弹的通用配置参数
    /// </summary>
    [CreateAssetMenu(menuName = "Flyweight/Projectile Settings")]
    public class ProjectileSettings : FlyweightSettings
    {
        /// <summary>
        /// 子弹销毁延迟时间（秒）
        /// </summary>
        public float despawnDelay = 5f;
        
        /// <summary>
        /// 子弹移动速度（单位/秒）
        /// </summary>
        public float speed = 10f;
        
        /// <summary>
        /// 子弹伤害值
        /// </summary>
        public float damage = 10f;
        
        /// <summary>
        /// 创建子弹享元对象的工厂方法
        /// </summary>
        /// <returns>返回创建的Projectile享元对象</returns>
        public override Flyweight Create()
        {
            var go = Instantiate(prefab);
            go.SetActive(false);
            go.name = prefab.name;
            
            var flyweight = go.AddComponent<Projectile>();
            flyweight.settings = this;
            
            return flyweight;
        }
    }
}