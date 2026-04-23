using System;
using System.Collections.Generic;
using UnityEngine;
using Utilities; // 引入工具库，为了使用 GetOrAdd 扩展方法
using Object = UnityEngine.Object; // 别名引用，防止与 System.Object 冲突

/// <summary>
/// 英雄类。
/// 作为游戏中的核心角色，它聚合了多个组件（生命值、法力值）。
/// 实现了 IVisitable 接口，使其成为一个“复合访问者节点”。
/// 当 Hero 被访问时，它会将访问请求广播给所有子组件。
/// </summary>
public class Hero : MonoBehaviour, IVisitable
{
    private AnimationManager animationManager;
    // 存储所有实现了 IVisitable 接口的子组件
    private List<IVisitable> visitableComponents = new List<IVisitable>();

    private void Start()
    {
        // 使用扩展方法 GetOrAdd 确保组件存在。
        // 这行代码既完成了依赖注入，又防止了空引用异常。
        // 如果 Hero 身上没有 HealthComponent，它会自动添加一个。
        visitableComponents.Add(gameObject.GetOrAdd<HealthComponent>());
        visitableComponents.Add(gameObject.GetOrAdd<ManaComponent>());
        
        Demo();
    }

    /// <summary>
    /// 实现 IVisitable 接口。
    /// 这里实现了“广播”逻辑：将访问者传递给列表中的每一个子组件。
    /// 这意味着，当一个道具被 Hero 拾取时，Hero 身上的所有相关组件（血条、蓝条）
    /// 都有机会对该道具做出反应。
    /// </summary>
    /// <param name="visitor">传入的访问者（例如 PowerUp）</param>
    public void Accept(IVisitor visitor)
    {
        foreach (var component in visitableComponents)
        {
            // 递归/委托调用：让子组件自己去接受访问
            component.Accept(visitor);
        }
    }

    #region DemoNullCoalescing
    
    /// <summary>
    /// 演示代码：展示不同的空值检查与组件获取策略。
    /// 这里通过对比三种方式，说明了为什么 GetOrAdd 是最优解。
    /// </summary>
    private void Demo()
    {
        // --- 准备阶段：模拟组件丢失 ---
        // 获取当前的 AnimationManager 组件
        animationManager = GetComponent<AnimationManager>();
        // 立即销毁它。这模拟了“开发者忘记挂载组件”或“组件被意外移除”的情况。
        DestroyImmediate(animationManager);
    
        // -----------------------------------------------------------------------
        // 策略一：传统方式（风险高）
        // -----------------------------------------------------------------------
        // 如果上面被销毁了，这里获取到的就是 null。
        // 后续代码如果直接使用 animationManager，会导致空引用异常。
        // animationManager = GetComponent<AnimationManager>();
        // CheckObjectNull(animationManager); // 输出: Object is null.

        // -----------------------------------------------------------------------
        // 策略二：使用 C# 8.0 空合并赋值运算符 ??=
        // -----------------------------------------------------------------------
        // 语法：如果左侧不为空，保持原值；如果为空，则执行右侧赋值。
        // 缺点：右侧必须是一个有效的对象引用。如果场景里真的没有这个组件，
        // GetComponent 依然返回 null，??= 也就无法解决问题。
        // 除非你先手动 AddComponent，否则这行代码救不了 null。
        // gameObject.AddComponent<AnimationManager>(); // 必须手动加，否则无效
        // animationManager = animationManager ??= GetComponent<AnimationManager>();
        // CheckObjectNull(animationManager);

        // -----------------------------------------------------------------------
        // 策略三：使用扩展方法 GetOrAdd（推荐）
        // -----------------------------------------------------------------------
        // 这是最健壮的写法。
        // 语义：“不管有没有，给我整一个回来。”
        // 内部逻辑：先尝试 Get，如果是 null，自动调用 AddComponent。
        // 结果：animationManager 永远不可能是 null。
        animationManager = gameObject.GetOrAdd<AnimationManager>();
    
        // 验证：输出 "Object is not null."
        CheckObjectNull(animationManager);
    }

    /// <summary>
    /// 辅助方法：检查对象是否为空并打印日志。
    /// </summary>
    private static void CheckObjectNull(Object obj)
    {
        string message = obj == null ? "Object is null." : "Object is not null.";
        Debug.Log(message);
    }

    #endregion
}