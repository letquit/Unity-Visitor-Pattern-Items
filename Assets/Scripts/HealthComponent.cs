using Sirenix.OdinInspector; // 引入 Odin 库，用于增强编辑器显示功能
using UnityEngine;

/// <summary>
/// 生命值组件。
/// 这是一个具体的“可访问元素”。
/// 它只负责维护自身的状态（血量），而将复杂的操作（如存档、UI更新）委托给访问者。
/// </summary>
public class HealthComponent : MonoBehaviour, IVisitable
{
    // [ShowInInspector] 是 Odin 的属性。
    // 它的作用是让私有字段在 Unity 的 Inspector 面板中可见且可编辑。
    // 这解决了“封装性”与“调试便利性”之间的矛盾：
    // 代码层面它是私有的（安全），编辑器层面它是公开的（方便配置）。
    [ShowInInspector] 
    private int health = 100;

    /// <summary>
    /// 实现 IVisitable 接口的核心方法。
    /// 这是访问者模式的“入口”。
    /// </summary>
    /// <param name="visitor">传入的访问者对象</param>
    public void Accept(IVisitor visitor)
    {
        // 核心魔法：将“this”（即当前 HealthComponent 实例）传递给访问者。
        // 这使得访问者可以调用针对 HealthComponent 的特定重载方法。
        // 如果没有这一行，访问者就只是一个普通的对象，无法感知到它正在处理生命值组件。
        visitor.Visit(this);
        
        Debug.Log("HealthComponent.Accept");
    }
    
    /// <summary>
    /// 增加生命值的公共方法。
    /// 这是修改私有字段 health 的唯一合法途径（除了通过反射或访问者）。
    /// </summary>
    /// <param name="health">要增加的数量（可以是负数）</param>
    public void AddHealth(int health)
    {
        this.health += health;
    }
}