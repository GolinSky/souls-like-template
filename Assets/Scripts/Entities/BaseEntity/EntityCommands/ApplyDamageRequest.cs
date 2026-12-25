using SoulsLike.Gameplay.Characters;
using SoulsLike.Gameplay.Combat;
using SoulsLike.Gameplay.Equipment;

namespace SoulsLike.Gameplay.Entities
{
    public readonly struct ApplyDamageRequest
    {
        public long SourceEntityId { get; }
        public ItemId WeaponId { get; }
        public CharacterActionId ActionId { get; }
        public DamageRequest Damage { get; }

        public ApplyDamageRequest(long sourceEntityId, ItemId weaponId, CharacterActionId actionId, DamageRequest damage)
        {
            SourceEntityId = sourceEntityId;
            WeaponId = weaponId;
            ActionId = actionId;
            Damage = damage;
        }
    }
}
