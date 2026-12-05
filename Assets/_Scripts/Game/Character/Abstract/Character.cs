using System.Collections;
using UnityEngine;

/// <summary>
/// Defines the core behaviour of a character.
/// Handles movement and animation while delegating
/// physics and animation implementation to components.
/// </summary>
[RequireComponent(typeof(MovementComponent))]
[RequireComponent(typeof(CharacterStatsComponent))]
public abstract class Character : MonoBehaviour
{
    //for Debug purposes only
    [Header("Essential Components")]
    [SerializeField] private CharacterStatsComponent stats;
    [SerializeField] private MovementComponent movement;
    [SerializeField] private CameraPanComponent aiming;
    [SerializeField] private AnimationComponent animator;
    [SerializeField] private CombatComponent combat;

    [SerializeField] private Transform AtkTracePoint;

    public CharacterStatsComponent Stats => stats;
    public MovementComponent Movement => movement;
    public CameraPanComponent Aiming => aiming;
    public AnimationComponent Animator => animator;
    public CombatComponent Combat => combat;

    protected virtual void Awake()
    {
        //init components
        stats = GetComponent<CharacterStatsComponent>();
        movement = GetComponent<MovementComponent>();
        aiming = GetComponent<CameraPanComponent>();
        animator = GetComponent<AnimationComponent>();
        combat = GetComponent<CombatComponent>();
    }

    #region Movement

    public virtual void Move(Vector2 direction)
    {
        // Debug.Log($"MOVE CALLED: {Time.frameCount}");

        // Clamp input to prevent faster diagonal movement.
        direction = Vector2.ClampMagnitude(direction, 1f);
        // Update movement direction.
        if (movement != null)
            movement.SetMoveDirection(direction);
        // Update facing direction only when meaningful input exists.
        if (direction.sqrMagnitude > 0.001f)
        {
            if (animator != null)
            {
                animator.SetFacingDirection(direction);
                animator.SetIsMoving(true);
            }
        }

    }

    public virtual void StopMoving()
    {
        if (movement != null)
            movement.StopMovement();

        if (animator != null)
            animator.SetIsMoving(false);
    }

    #endregion

    #region Combat

    public void Attack()
    {
        animator.SetComboIndex(combat.GetComboIndex());
        animator.SetIsAttacking();
        combat.AttackDamage(AtkTracePoint);
        combat.UpdateComboIndex();
    }

    #endregion

    
}
