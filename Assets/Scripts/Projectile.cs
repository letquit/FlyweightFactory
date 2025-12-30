using System.Collections;
using UnityEngine;

namespace Flyweight
{
    /// <summary>
    /// 子弹类，继承自Flyweight，用于管理可复用的子弹对象
    /// </summary>
    public class Projectile : Flyweight
    {
        /// <summary>
        /// 获取当前子弹的设置配置，类型转换为ProjectileSettings
        /// </summary>
        private new ProjectileSettings settings => (ProjectileSettings) base.settings;
        
        /// <summary>
        /// 当对象被激活时调用，启动延迟销毁协程
        /// </summary>
        private void OnEnable()
        {
            StartCoroutine(DespawnAfterDelay(settings.despawnDelay));
        }

        /// <summary>
        /// 每帧更新子弹位置，使子弹向前移动
        /// </summary>
        private void Update()
        {
            transform.Translate(Vector3.forward * (settings.speed * Time.deltaTime));
        }

        /// <summary>
        /// 延迟销毁协程，在指定延迟时间后将对象返回到对象池
        /// </summary>
        /// <param name="delay">销毁延迟时间</param>
        /// <returns>协程迭代器</returns>
        private IEnumerator DespawnAfterDelay(float delay)
        {
            yield return Helpers.GetWaitForSeconds(delay);
            FlyweightFactory.ReturnToPool(this);
        }
    }
}