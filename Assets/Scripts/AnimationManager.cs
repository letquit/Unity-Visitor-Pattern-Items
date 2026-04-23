using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 动画管理器。
/// 负责管理角色的 Animator 组件，提供高性能的动画播放接口。
/// 使用哈希值优化查找性能，并封装了动画时长的查询逻辑。
/// </summary>
[RequireComponent(typeof(Animator))]
public class AnimationManager : MonoBehaviour
{
    private Animator animator;

    #region Animation Hashes and Durations

    // 使用 Animator.StringToHash 预先计算动画状态名的哈希值。
    // 这比在运行时使用字符串比较要快得多，是 Unity 动画性能优化的最佳实践。
    private static readonly int AttackHash = Animator.StringToHash("Attack02_SwordAndShiled");
    private static readonly int SpinHash = Animator.StringToHash("Attack04_SwordAndShiled");
    private static readonly int JumpHash = Animator.StringToHash("JumpFull_Spin_RM_SwordAndShield");
    private static readonly int IdleHash = Animator.StringToHash("Idle_Normal_SwordAndShield");

    // 动画切换的过渡时间（秒）。
    // 0.1f 表示在 0.1 秒内平滑过渡到新动画，避免动作突兀跳变。
    private const float crossFadeDuration = 0.1f;

    // 动画时长映射表。
    // 键：动画状态的哈希值；值：动画的持续时间。
    // 这种设计将“数据”与“逻辑”分离，方便调整数值而不修改代码。
    private readonly Dictionary<int, float> animationDuration = new()
    {
        { AttackHash, 0.53f }, // 攻击动画时长
        { SpinHash, 0.53f },   // 旋转攻击时长
        { JumpHash, 0.75f },   // 跳跃动画时长
        { IdleHash, 0f }       // 待机动画通常循环播放，时长设为 0 或忽略
    };

    #endregion
    
    /// <summary>
    /// 初始化：获取 Animator 组件引用。
    /// </summary>
    private void Awake() => animator = GetComponent<Animator>();

    /// <summary>
    /// 播放攻击动画。
    /// </summary>
    /// <returns>返回动画持续时间，用于连招或冷却计算</returns>
    public float Attack() => PlayAnimation(AttackHash);

    /// <summary>
    /// 播放旋转攻击动画。
    /// </summary>
    /// <returns>返回动画持续时间</returns>
    public float Spin() => PlayAnimation(SpinHash);

    /// <summary>
    /// 播放跳跃动画。
    /// </summary>
    /// <returns>返回动画持续时间</returns>
    public float Jump() => PlayAnimation(JumpHash);

    /// <summary>
    /// 播放待机动画。
    /// </summary>
    /// <returns>返回 0（因为待机通常是循环的）</returns>
    public float Idle() => PlayAnimation(IdleHash);

    /// <summary>
    /// 核心播放逻辑：使用 CrossFade 平滑过渡到指定动画，并返回时长。
    /// </summary>
    /// <param name="animationHash">目标动画的哈希值</param>
    /// <returns>目标动画的持续时间</returns>
    private float PlayAnimation(int animationHash)
    {
        // 交叉淡入淡出到目标动画
        animator.CrossFade(animationHash, crossFadeDuration);
        
        // 从字典中获取并返回该动画的预设时长
        // 调用者可以利用这个返回值来锁定玩家输入，直到动画播放完毕
        return animationDuration[animationHash];
    }
}