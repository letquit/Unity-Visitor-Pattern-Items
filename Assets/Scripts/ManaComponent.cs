using Sirenix.OdinInspector; // 引入 Odin 库，用于在编辑器中显示私有字段
using UnityEngine;

/// <summary>
/// 法力值组件。
/// 类似于 HealthComponent，它负责维护角色的法力值状态。
/// 通过实现 IVisitable，它允许外部访问者对其进行操作（如存档、恢复、消耗）。
/// </summary>
public class ManaComponent : MonoBehaviour, IVisitable
{
    // [ShowInInspector] 属性让私有字段 mana 在 Unity 编辑器面板中可见。
    // 这允许策划或开发者在不修改代码的情况下调整初始法力值，或在运行时观察其变化。
    [ShowInInspector] 
    private int mana = 100;
    
    /// <summary>
    /// 实现 IVisitable 接口的核心方法。
    /// 接收访问者并允许其访问当前组件。
    /// </summary>
    /// <param name="visitor">具体的访问者实例</param>
    public void Accept(IVisitor visitor)
    {
        // 将当前 ManaComponent 实例（this）传递给访问者。
        // 这一步至关重要，它让访问者知道：“嘿，我现在正在处理一个法力值组件”。
        // 访问者可以利用这一点执行特定于法力值的逻辑。
        visitor.Visit(this);
        
        // 调试日志，用于验证 Accept 方法是否被正确调用
        Debug.Log("ManaComponent.Accept");
    }

    /// <summary>
    /// 增加法力值的公共方法。
    /// 封装了对私有字段的修改，确保数据的一致性。
    /// </summary>
    /// <param name="mana">要增加的法力值数量（可以是负数表示消耗）</param>
    public void AddMana(int mana)
    {
        this.mana += mana;
    }
}