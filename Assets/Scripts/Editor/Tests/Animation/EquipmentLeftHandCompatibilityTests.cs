using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using SoulsLike.Gameplay.Equipment;

namespace SoulsLike.Editor.Tests.Animation
{
    public sealed class EquipmentLeftHandCompatibilityTests
    {
        private const string ITEM_DATABASE_PATH = "Assets/Settings/Data/Items/ItemDatabase.asset";
        private const string WEAPON_DATABASE_PATH = "Assets/Settings/Data/Items/WeaponDatabase.asset";
        private const string SHIELD_DATABASE_PATH = "Assets/Settings/Data/Items/ShieldDatabase.asset";
        private const string CONSUMABLE_DATABASE_PATH = "Assets/Settings/Data/Items/ConsumableDatabase.asset";

        private GameObject _gameObject;

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_gameObject);
        }

        [Test]
        public void Assign_LeftHandWeapon_RejectsBeforeProfileSelectionAndExcludesWeaponFromCompatibleEntries()
        {
            EquipmentComponent equipment = CreateEquipmentComponent(
                out InventoryComponent inventory);
            InventoryEntry weapon = inventory.Add(ItemId.GreatSword, 1).Single();
            InventoryEntry shield = inventory.Add(ItemId.WoodenShield, 1).Single();

            Assert.That(
                () => equipment.Assign(EquipmentSlotId.LeftHand1, weapon.EntryId),
                Throws.TypeOf<InvalidOperationException>());

            string[] compatibleEntryIds = equipment
                .GetCompatibleEntries(EquipmentSlotId.LeftHand1)
                .Select(entry => entry.EntryId.Value)
                .ToArray();
            Assert.That(compatibleEntryIds, Does.Not.Contain(weapon.EntryId.Value));
            Assert.That(compatibleEntryIds, Does.Contain(shield.EntryId.Value));
        }

        [Test]
        public void CalculateEquippedWeight_SumsAssignedItemsOnly()
        {
            EquipmentComponent equipment = CreateEquipmentComponent(
                out InventoryComponent inventory);
            InventoryEntry weapon = inventory.Add(ItemId.GreatSword, 1).Single();
            InventoryEntry shield = inventory.Add(ItemId.WoodenShield, 1).Single();
            ItemCatalog catalog = CreateItemCatalog();
            float weaponWeight = catalog.GetItem(ItemId.GreatSword).Weight;
            float shieldWeight = catalog.GetItem(ItemId.WoodenShield).Weight;

            Assert.That(equipment.CalculateEquippedWeight(), Is.Zero);

            equipment.Assign(EquipmentSlotId.RightHand1, weapon.EntryId);
            Assert.That(equipment.CalculateEquippedWeight(), Is.EqualTo(weaponWeight));

            equipment.Assign(EquipmentSlotId.LeftHand1, shield.EntryId);
            Assert.That(equipment.CalculateEquippedWeight(), Is.EqualTo(weaponWeight + shieldWeight));
        }

        [Test]
        public void IsCompatible_RightHandWeaponAndLeftHandShield_AreSupported()
        {
            ItemCatalog catalog = CreateItemCatalog();

            Assert.That(
                EquipmentSlotCatalog.IsCompatible(
                    catalog.GetItem(ItemId.GreatSword),
                    EquipmentSlotId.RightHand1),
                Is.True);
            Assert.That(
                EquipmentSlotCatalog.IsCompatible(
                    catalog.GetItem(ItemId.WoodenShield),
                    EquipmentSlotId.LeftHand1),
                Is.True);
        }

        private EquipmentComponent CreateEquipmentComponent(out InventoryComponent inventory)
        {
            ItemCatalog catalog = CreateItemCatalog();
            _gameObject = new GameObject("Equipment Left-Hand Compatibility Test");
            inventory = _gameObject.AddComponent<InventoryComponent>();
            inventory.Model = new InventoryModel();
            inventory.InjectDependencies(catalog, null);

            var equipment = _gameObject.AddComponent<EquipmentComponent>();
            equipment.Model = new EquipmentModel();
            equipment.InjectDependencies(inventory, catalog, null, null);
            return equipment;
        }

        private static ItemCatalog CreateItemCatalog()
        {
            return new ItemCatalog(
                AssetDatabase.LoadAssetAtPath<ItemDatabase>(ITEM_DATABASE_PATH),
                AssetDatabase.LoadAssetAtPath<WeaponDatabase>(WEAPON_DATABASE_PATH),
                AssetDatabase.LoadAssetAtPath<ShieldDatabase>(SHIELD_DATABASE_PATH),
                AssetDatabase.LoadAssetAtPath<ConsumableDatabase>(CONSUMABLE_DATABASE_PATH));
        }
    }
}
