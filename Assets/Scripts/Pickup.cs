using UnityEngine;

/// <summary>
/// 拾取物组件。
/// 挂载在场景中的道具（如药水瓶、宝箱）上。
/// 当玩家或其他实体接触该道具时，触发增益效果并销毁自身。
/// </summary>
public class Pickup : MonoBehaviour
{
    // 在编辑器中拖入一个 PowerUp 资源（ScriptableObject）。
    // 这个资源定义了拾取该道具后会发生什么（例如：加多少血，加多少蓝）。
    public PowerUp PowerUp;

    /// <summary>
    /// 物理触发器回调。
    /// 当其他碰撞体进入此物体的触发区域时调用。
    /// </summary>
    /// <param name="other">碰撞体信息</param>
    private void OnTriggerEnter(Collider other)
    {
        // 尝试获取碰撞物体上的 IVisitable 组件。
        // 这是一种通用的查找方式：我们不关心它是 Player 还是 Enemy，
        // 只要它能被“访问”（即实现了 IVisitable），它就能拾取道具。
        var visitable = other.GetComponent<IVisitable>();
        
        // 如果对方是可以被访问的实体
        if (visitable != null)
        {
            // 核心逻辑：让实体“接受”这个 PowerUp 访问者。
            // 这将触发 PowerUp 内部的反射逻辑，自动寻找实体身上的 HealthComponent 或 ManaComponent
            // 并应用相应的数值加成。
            visitable.Accept(PowerUp);
            
            // 道具被拾取后，销毁自身（GameObject）。
            Destroy(gameObject);
        }
    }
}