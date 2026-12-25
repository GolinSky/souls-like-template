using System;
using System.Reflection;
using System.Runtime.Serialization;
using NUnit.Framework;
using UnityEngine;

namespace SoulsLike.Tests.EnemyRuntime
{
    public sealed class EnemyTimingTests
    {
        [Test]
        public void Profile_ExposesPostActionDecisionDelaySeconds()
        {
            Type profileType = GetRequiredType("SoulsLike.Gameplay.Enemy.EnemyBehaviourProfile");

            PropertyInfo delayProp = profileType.GetProperty("PostActionDecisionDelaySeconds");
            PropertyInfo waitProp = profileType.GetProperty("WaitSeconds");

            Assert.That(delayProp, Is.Not.Null, "EnemyBehaviourProfile must expose PostActionDecisionDelaySeconds.");
            Assert.That(waitProp, Is.Not.Null, "EnemyBehaviourProfile must expose backward-compatible WaitSeconds.");

            ScriptableObject profile = ScriptableObject.CreateInstance(profileType);
            try
            {
                FieldInfo field = profileType.GetField("postActionDecisionDelaySeconds", BindingFlags.Instance | BindingFlags.NonPublic);
                field.SetValue(profile, 0.45f);

                Assert.That((float)delayProp.GetValue(profile), Is.EqualTo(0.45f));
                Assert.That((float)waitProp.GetValue(profile), Is.EqualTo(0.45f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(profile);
            }
        }

        [Test]
        public void Goals_ExposeDedicatedTimerFields_AndControllerHasNoWaitUntil()
        {
            Type controllerType = GetRequiredType("SoulsLike.Gameplay.Enemy.EnemyController");
            Type patrolType = GetRequiredType("SoulsLike.Gameplay.Enemy.EnemyPatrolGoal");
            Type combatType = GetRequiredType("SoulsLike.Gameplay.Enemy.EnemyCombatGoal");

            FieldInfo waitUntilField = controllerType.GetField("_waitUntil", BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo patrolWaitField = patrolType.GetField("_patrolWaitUntil", BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo postActionField = combatType.GetField("_postActionDecisionUntil", BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.That(waitUntilField, Is.Null, "EnemyController must not have a generic _waitUntil field.");
            Assert.That(patrolWaitField, Is.Not.Null, "EnemyPatrolGoal must have _patrolWaitUntil.");
            Assert.That(postActionField, Is.Not.Null, "EnemyCombatGoal must have _postActionDecisionUntil.");
        }

        [Test]
        public void CombatGoal_ActionCompletion_SetsPostActionDelay_OnlyForLocomotionMode()
        {
            Type combatType = GetRequiredType("SoulsLike.Gameplay.Enemy.EnemyCombatGoal");
            Type executorType = GetRequiredType("SoulsLike.Gameplay.Enemy.EnemyActionExecutor");
            Type profileType = GetRequiredType("SoulsLike.Gameplay.Enemy.EnemyBehaviourProfile");
            Type actorType = GetRequiredType("SoulsLike.Gameplay.Enemy.EnemyActor");
            Type coordinatorType = GetRequiredType("SoulsLike.Gameplay.Enemy.EnemyGroupCoordinator");
            Type modeType = GetRequiredType("SoulsLike.Gameplay.Enemy.EnemyExecutionMode");

            var gameObject = new GameObject("TimingTestEnemy");
            ScriptableObject profile = ScriptableObject.CreateInstance(profileType);
            try
            {
                FieldInfo delayField = profileType.GetField("postActionDecisionDelaySeconds", BindingFlags.Instance | BindingFlags.NonPublic);
                delayField.SetValue(profile, 0.5f);

                Component actor = gameObject.AddComponent(actorType);
                FieldInfo profileField = actorType.GetField("<BehaviourProfile>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
                    ?? actorType.GetField("behaviourProfile", BindingFlags.Instance | BindingFlags.NonPublic);
                profileField.SetValue(actor, profile);

                Component executor = gameObject.AddComponent(executorType);
                object combatGoal = FormatterServices.GetUninitializedObject(combatType);

                object coordinator = Activator.CreateInstance(coordinatorType, 1, 3f);

                // Inject actor, executor, coordinator into the combat goal
                combatType.GetField("_actor", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(combatGoal, actor);
                combatType.GetField("_executor", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(combatGoal, executor);
                combatType.GetField("_groupCoordinator", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(combatGoal, coordinator);

                // This test assembly cannot name the clock contract, so it sets the time of the real clock.
                const float NOW = 7f;
                Type clockType = GetRequiredType("SoulsLike.Platform.Scenes.GameplayClock");
                object clock = FormatterServices.GetUninitializedObject(clockType);
                clockType.GetField("<Now>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(clock, NOW);
                combatType.GetField("_clock", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(combatGoal, clock);

                FieldInfo postActionField = combatType.GetField("_postActionDecisionUntil", BindingFlags.Instance | BindingFlags.NonPublic);
                MethodInfo onCompletedMethod = combatType.GetMethod("OnActionCompleted");

                // 1. When executor Mode is Action (intermediate combo move), delay should NOT be set
                executorType.GetField("<Mode>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(executor, Enum.Parse(modeType, "Action"));
                postActionField.SetValue(combatGoal, 0f);

                onCompletedMethod.Invoke(combatGoal, new object[] { null });
                Assert.That((float)postActionField.GetValue(combatGoal), Is.EqualTo(0f), "Intermediate combo completion must not set post-action delay.");

                // 2. When executor Mode is Locomotion (final completion), delay MUST be set
                executorType.GetField("<Mode>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(executor, Enum.Parse(modeType, "Locomotion"));

                onCompletedMethod.Invoke(combatGoal, new object[] { null });
                Assert.That((float)postActionField.GetValue(combatGoal), Is.EqualTo(NOW + 0.5f), "Action chain completion must set post-action delay from the gameplay clock.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(gameObject);
                UnityEngine.Object.DestroyImmediate(profile);
            }
        }

        private static Type GetRequiredType(string typeName)
        {
            Type direct = Type.GetType(typeName);
            if (direct != null)
            {
                return direct;
            }

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type type = assembly.GetType(typeName);
                if (type != null)
                {
                    return type;
                }
            }

            throw new InvalidOperationException($"Type '{typeName}' was not loaded.");
        }
    }
}
