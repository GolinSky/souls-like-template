using System;
using UnityEngine;
using SoulsLike.Gameplay.Characters;
using SoulsLike.Gameplay.Combat;

namespace SoulsLike.Gameplay.Animation
{
    /// <summary>Stores Character animator hashes and layer names.</summary>
    internal static class CharacterAnimatorParameters
    {
        internal static readonly int AnimIdHorizontal = Animator.StringToHash("Horizontal");
        internal static readonly int AnimIdVertical = Animator.StringToHash("Vertical");
        internal static readonly int AnimIdGrounded = Animator.StringToHash("Grounded");
        internal static readonly int AnimIdVerticalVelocity = Animator.StringToHash("VerticalVelocity");
        internal static readonly int AnimIdLandingType = Animator.StringToHash("LandingType");
        internal static readonly int AnimIdJump = Animator.StringToHash("Jump");
        internal static readonly int AnimIdRoll = Animator.StringToHash("Roll");
        internal static readonly int SprintRollInterruptTrigger = Animator.StringToHash("SprintRollInterrupt");
        internal static readonly int AnimIdBackStep = Animator.StringToHash("BackStep");
        internal static readonly int AnimIdRollHorizontal = Animator.StringToHash("RollHorizontal");
        internal static readonly int AnimIdRollVertical = Animator.StringToHash("RollVertical");
        internal static readonly int AnimIdCrouch = Animator.StringToHash("Crouch");
        internal static readonly int AnimIdTurn = Animator.StringToHash("Turn");
        internal static readonly int AnimIdMoving = Animator.StringToHash("Moving");
        internal static readonly int AnimIdSpeed = Animator.StringToHash("Speed");
        internal static readonly int AnimIdLockOn = Animator.StringToHash("LockOn");
        internal static readonly int SpawnTrigger = Animator.StringToHash("Spawn");
        internal static readonly int HitFrontTrigger = Animator.StringToHash("HitFront");
        internal static readonly int HitBackTrigger = Animator.StringToHash("HitBack");
        internal static readonly int HitLeftTrigger = Animator.StringToHash("HitLeft");
        internal static readonly int HitRightTrigger = Animator.StringToHash("HitRight");
        internal static readonly int BlockedTrigger = Animator.StringToHash("Blocked");
        internal static readonly int GuardBrokenTrigger = Animator.StringToHash("GuardBroken");
        internal static readonly int ParriedTrigger = Animator.StringToHash("Parried");
        internal static readonly int PoiseStaggeredTrigger = Animator.StringToHash("PoiseStaggered");
        internal static readonly int StanceBrokenTrigger = Animator.StringToHash("StanceBroken");
        internal static readonly int DeathTrigger = Animator.StringToHash("Death");
        internal static readonly int LightAttackTrigger = Animator.StringToHash("LightAttack");
        internal static readonly int LightAttackAltTrigger = Animator.StringToHash("LightAttackAlt");
        internal static readonly int HeavyAttackTrigger = Animator.StringToHash("HeavyAttack");
        internal static readonly int HeavyAttackAltTrigger = Animator.StringToHash("ChargedHeavyAttack");
        internal static readonly int ChargedSpeedParameter = Animator.StringToHash("ChargedSpeed");
        internal static readonly int RollAttackTrigger = Animator.StringToHash("RollAttack");
        internal static readonly int BackStepAttackTrigger = Animator.StringToHash("BackStepAttack");
        internal static readonly int RunAttackTrigger = Animator.StringToHash("RunAttack");
        internal static readonly int SpecialAttackTrigger = Animator.StringToHash("SpecialAttack");
        internal static readonly int ParryTrigger = Animator.StringToHash("Parry");
        internal static readonly int LeftLightAttackTrigger = Animator.StringToHash("LeftLightAttack");
        internal static readonly int LeftLightAttackAltTrigger = Animator.StringToHash("LeftLightAttackAlt");
        internal static readonly int WeaponBlockParameter = Animator.StringToHash("WeaponBlock");
        internal static readonly int ShieldBlockParameter = Animator.StringToHash("ShieldBlock");
        internal static readonly int EquipmentSwapOutTrigger = Animator.StringToHash("EquipmentSwapOut");
        internal static readonly int EquipmentSwapInTrigger = Animator.StringToHash("EquipmentSwapIn");
        internal static readonly int LeftEquipmentSwapOutTrigger = Animator.StringToHash("LeftEquipmentSwapOut");
        internal static readonly int LeftEquipmentSwapInTrigger = Animator.StringToHash("LeftEquipmentSwapIn");
        internal static readonly int GraceUnblockTrigger = Animator.StringToHash("GraceUnblock");
        internal static readonly int GraceRestStartTrigger = Animator.StringToHash("GraceRestStart");
        internal static readonly int GraceRestEndTrigger = Animator.StringToHash("GraceRestEnd");
        internal static readonly int CriticalAttackTrigger = Animator.StringToHash("CriticalAttack");
        internal static readonly int ItemDrinkTrigger = Animator.StringToHash("ItemDrink");
        internal static readonly int ItemDrinkEmptyTrigger = Animator.StringToHash("ItemDrinkEmpty");
        internal static readonly int AnimIdIsOnLadder = Animator.StringToHash("IsOnLadder");
        internal static readonly int AnimIdLadderClimbSpeed = Animator.StringToHash("LadderClimbSpeed");
        internal static readonly int AnimIdLadderSlide = Animator.StringToHash("LadderSlide");
        internal static readonly int LadderIdleTrigger = Animator.StringToHash("LadderIdle");
        internal static readonly int LadderEnterBottomTrigger = Animator.StringToHash("LadderEnterBottom");
        internal static readonly int LadderEnterTopTrigger = Animator.StringToHash("LadderEnterTop");
        internal static readonly int LadderExitBottomTrigger = Animator.StringToHash("LadderExitBottom");
        internal static readonly int LadderExitTopTrigger = Animator.StringToHash("LadderExitTop");
        internal static readonly int LadderPunchTrigger = Animator.StringToHash("LadderPunch");
        internal static readonly int LadderKickTrigger = Animator.StringToHash("LadderKick");
        internal static readonly int LadderDrinkTrigger = Animator.StringToHash("LadderDrink");
        internal static readonly int LadderUnlockTrigger = Animator.StringToHash("LadderUnlock");
        internal static readonly int FreeLocomotionState = Animator.StringToHash("FreeLocomotion");
        internal static readonly int GraceRestIdleState = Animator.StringToHash("GraceRestIdle");
        internal const string ONE_HANDED_LAYER = "OneHandedLayer";
        internal const string TWO_HANDED_LAYER = "TwoHandedLayer";
        internal const string UPPER_BODY_ACTIONS_LAYER = "UpperBodyActions";
        internal const string FULL_BODY_ACTIONS_LAYER = "FullBodyActions";
        internal const string LADDER_LAYER = "Ladder";

        internal static int GetRightAttackTrigger(AttackType attackType)
        {
            return attackType switch
            {
                AttackType.LightAttack => LightAttackTrigger,
                AttackType.LightAttackAlt => LightAttackAltTrigger,
                AttackType.RollingLightAttack => RollAttackTrigger,
                AttackType.SprintingAttack => RunAttackTrigger,
                AttackType.HeavyAttack => HeavyAttackTrigger,
                AttackType.HeavyAttackAlt => HeavyAttackAltTrigger,
                AttackType.SpecialAttack => SpecialAttackTrigger,
                AttackType.BackStepAttack => BackStepAttackTrigger,
                _ => throw new ArgumentOutOfRangeException(nameof(attackType), attackType, null)
            };
        }
    }
}
