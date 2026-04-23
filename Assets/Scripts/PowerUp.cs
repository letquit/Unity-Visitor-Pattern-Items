using System;
using System.Reflection; // 引入反射命名空间，用于动态获取方法信息
using UnityEngine;

/// <summary>
/// 增益道具类。
/// 继承 ScriptableObject 使其成为可配置的 Unity 资源。
/// 实现 IVisitor 使其能够访问并修改游戏对象的状态。
/// 这是一个典型的“数据驱动”设计：数值在编辑器配置，逻辑在代码处理。
/// </summary>
[CreateAssetMenu(fileName = "PowerUp", menuName = "PowerUp")]
public class PowerUp : ScriptableObject, IVisitor
{
    // 在编辑器中可配置的数值。
    // 你可以创建多个 PowerUp 资产，分别设置不同的血量和蓝量加成。
    public int HealthBonus = 10;
    public int ManaBonus = 10;

    /// <summary>
    /// 访问者接口的通用入口。
    /// 使用反射机制来动态寻找并调用针对特定类型的 Visit 方法。
    /// 这种技术被称为“反射多态”或“动态分发”。
    /// </summary>
    /// <param name="o">被访问的对象（例如 HealthComponent 实例）</param>
    public void Visit(object o)
    {
        // 获取当前对象的具体类型（例如 HealthComponent）
        Type objectType = o.GetType();
        
        // 尝试在当前类（PowerUp）中查找名为 "Visit" 的方法
        // 查找条件：方法名是 "Visit"，且参数类型列表包含一个 objectType 类型的参数
        MethodInfo visitMethod = GetType().GetMethod("Visit", new Type[] { objectType });
        
        // 检查条件：
        // 1. 找到了对应的方法 (visitMethod != null)
        // 2. 找到的不是 Visit(object) 本身（防止死循环或调用默认方法）
        if (visitMethod != null && visitMethod != GetType().GetMethod("Visit", new Type[] { typeof(object) }))
        {
            // 动态调用找到的方法
            // 例如：如果 o 是 HealthComponent，这里实际上调用了 Visit(HealthComponent hc)
            visitMethod.Invoke(this, new object[] { o });
        }
        else
        {
            // 如果没有找到针对该类型的特定处理方法，则执行默认逻辑
            DefaultVisit(o);
        }
    }
    
    /// <summary>
    /// 默认访问逻辑。
    /// 当访问者遇到不支持的组件类型时调用。
    /// </summary>
    private void DefaultVisit(object o)
    {
        Debug.Log("PowerUp.DefaultVisit");
    }
    
    /// <summary>
    /// 针对生命值组件的具体访问逻辑。
    /// 当反射检测到传入对象是 HealthComponent 时，会自动调用此方法。
    /// </summary>
    public void Visit(HealthComponent healthComponent)
    {
        // 调用组件的公共方法修改状态
        healthComponent.AddHealth(HealthBonus);
        Debug.Log("PowerUp.Visit(HealthComponent)");
    }
    
    /// <summary>
    /// 针对法力值组件的具体访问逻辑。
    /// 当反射检测到传入对象是 ManaComponent 时，会自动调用此方法。
    /// </summary>
    public void Visit(ManaComponent manaComponent)
    {
        // 调用组件的公共方法修改状态
        manaComponent.AddMana(ManaBonus);
        Debug.Log("PowerUp.Visit(ManaComponent)");
    }
}