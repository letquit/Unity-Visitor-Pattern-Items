using UnityEngine;

namespace Utilities {
    /// <summary>
    /// GameObject 扩展类。
    /// 提供便捷的方法来操作 GameObject 及其组件。
    /// 这是一个静态工具类，通过扩展方法增强 Unity 原生类的功能。
    /// </summary>
    public static class GameObjectExtensions {
        
        /// <summary>
        /// 获取或添加组件。
        /// 如果 GameObject 上已经存在组件 T，则返回该组件；
        /// 如果不存在，则添加组件 T 并返回新添加的实例。
        /// 这是一个非常常用的“懒汉式”工具方法，避免了空引用检查的繁琐代码。
        /// </summary>
        /// <typeparam name="T">需要获取或添加的组件类型 (必须继承自 Component)</typeparam>
        /// <param name="gameObject">目标 GameObject (使用 this 关键字使其成为扩展方法)</param>
        /// <returns>组件 T 的引用（无论是已存在的还是新添加的）</returns>
        public static T GetOrAdd<T>(this GameObject gameObject) where T : Component {
            // 尝试获取已存在的组件
            // GetComponent 是 Unity 的原生方法，用于查找组件
            T component = gameObject.GetComponent<T>();
            
            // 三元运算符：如果 component 不为空，直接返回；否则调用 AddComponent 添加并返回
            return component != null ? component : gameObject.AddComponent<T>();
        }

        /// <summary>
        /// 检查是否包含指定类型的组件。
        /// 相比直接写 GetComponent<T>() != null，这种方法提供了更好的语义可读性。
        /// </summary>
        /// <typeparam name="T">要检查的组件类型</typeparam>
        /// <param name="gameObject">目标 GameObject</param>
        /// <returns>如果存在组件 T 则返回 true，否则返回 false</returns>
        public static bool Has<T>(this GameObject gameObject) where T : Component
        {
            // 尝试获取组件，并判断是否为空
            // 这是一个纯粹的查询操作，不会修改 GameObject 的状态
            return gameObject.GetComponent<T>() != null;
        }
    }
}