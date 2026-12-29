using UnityEngine;
using System.Collections;
using System;

namespace PlayerSystem
{
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] private PlayerData basePlayerData;

        // both of these original references will be getting changed to different objects during runtime which will mean we'll have to destroy and remake a new cur object each time and then apply the passive which is annoying
        [SerializeField] private PrimaryWeapon baseWeaponData;
        [SerializeField] private ToolData baseToolData;

        [SerializeField] private PassiveObject curPassive;

        // this data will get altered by the passive and is what the rest of the player system will get when accessing the players data
        private PlayerData curPlayerData;
        private PrimaryWeapon curWeaponData;
        private ToolData curToolData;

        // these actions fire when their corrosponding data is updated and the corrosponding scripts that use that data see that and update their references
        public event Action OnPlayerDataChanged;
        public event Action OnPrimaryWeaponDataChanged;
        public event Action OnToolDataChanged;

        #region Private Methods
        private void Awake()
        {
            /*if (basePlayerData != null) curPlayerData = Instantiate(basePlayerData);
            else Debug.LogError("Base player data missing from the PlayerStats script.");
            // this call will happen in the shop/equip menu later on when we have those
            EquipPassive(curPassive);*/
        }

        private void Start()
        {
            EquipPassivePlayer();
            StartCoroutine(WaitBeforeEquipPassive());
        }

        private void OnDestroy()
        {
            if (curPlayerData != null) Destroy(curPlayerData);
            if (curWeaponData != null) Destroy(curWeaponData);
            if (curToolData != null) Destroy(curToolData);
        }

        // individual equip methods are for when the data that the passive is affecting gets updated as opposed to the passive itself
        private void EquipPassivePlayer()
        {
            // reset player data to clear any previous passives that mightve been applied to it
            if (curPlayerData != null) Destroy(curPlayerData);
            curPlayerData = Instantiate(basePlayerData);

            // apply any passive modifiers to the player
            StatModifier[] modifiers = curPassive.Modifiers;
            for (int i = 0; i < modifiers.Length; i++)
            {
                StatModifier curModifier = modifiers[i];

                switch (curModifier.Stat)
                {
                    case Stat.MoveSpeed:
                        float newMoveSpeed = ChangeStatBy(curPlayerData.MoveSpeed, curModifier.Type, curModifier.Amount);
                        curPlayerData.SetMoveSpeed(newMoveSpeed);
                        break;
                    case Stat.Mass:
                        float newMass = ChangeStatBy(curPlayerData.Mass, curModifier.Type, curModifier.Amount);
                        curPlayerData.SetMass(newMass);
                        break;
                    case Stat.Acceleration:
                        float newAcceleration = ChangeStatBy(curPlayerData.Acceleration, curModifier.Type, curModifier.Amount);
                        curPlayerData.SetAcceleration(newAcceleration);
                        break;
                    case Stat.Deceleration:
                        float newDeceleration = ChangeStatBy(curPlayerData.Deceleration, curModifier.Type, curModifier.Amount);
                        curPlayerData.SetDeceleration(newDeceleration);
                        break;
                    case Stat.MaxVelocity:
                        float newMaxVelocity = ChangeStatBy(curPlayerData.MaxVelocity, curModifier.Type, curModifier.Amount);
                        curPlayerData.SetMaxVelocity(newMaxVelocity);
                        break;
                    case Stat.Impulse:
                        float newImpulse = ChangeStatBy(curPlayerData.Impulse, curModifier.Type, curModifier.Amount);
                        curPlayerData.SetImpulse(newImpulse);
                        break;
                    case Stat.MaxHealth:
                        float newMaxHealth = ChangeStatBy(curPlayerData.MaxHealth, curModifier.Type, curModifier.Amount);
                        curPlayerData.SetMaxHealth(newMaxHealth);
                        break;
                    case Stat.ReviveHealth:
                        float newReviveHealth = ChangeStatBy(curPlayerData.ReviveHealth, curModifier.Type, curModifier.Amount);
                        curPlayerData.SetReviveHealth(newReviveHealth);
                        break;
                    case Stat.IframeDuration:
                        float newIframeDuration = ChangeStatBy(curPlayerData.IframeDuration, curModifier.Type, curModifier.Amount);
                        curPlayerData.SetIframeDuration(newIframeDuration);
                        break;
                    case Stat.DamageSpeedDecrease:
                        float newDamageSpeedDecrease = ChangeStatBy(curPlayerData.DamageSpeedDecrease, curModifier.Type, curModifier.Amount);
                        curPlayerData.SetDamageSpeedDecrease(newDamageSpeedDecrease);
                        break;
                }
            }

            OnPlayerDataChanged?.Invoke();
        }

        // individual equip methods are for when the data that the passive is affecting gets updated as opposed to the passive itself
        private void EquipPassivePrimaryWeapon()
        {
            // reset the weapon data since the weapon may have changed/been updated since this was last called
            if (curWeaponData != null) Destroy(curWeaponData);
            curWeaponData = Instantiate(baseWeaponData);

            // apply any passive modifiers to the weapon
            StatModifier[] modifiers = curPassive.Modifiers;
            for (int i = 0; i < modifiers.Length; i++)
            {
                StatModifier curModifier = modifiers[i];

                switch (curModifier.Stat)
                {
                    case Stat.Spread:
                        float newSpread = ChangeStatBy(curWeaponData.Spread, curModifier.Type, curModifier.Amount);
                        curWeaponData.SetSpread(newSpread);
                        break;
                    case Stat.ReloadTime:
                        float newReloadTime = ChangeStatBy(curWeaponData.ReloadTime, curModifier.Type, curModifier.Amount);
                        curWeaponData.SetReloadTime(newReloadTime);
                        break;
                    case Stat.Recoil:
                        float newRecoil = ChangeStatBy(curWeaponData.Recoil, curModifier.Type, curModifier.Amount);
                        curWeaponData.SetRecoil(newRecoil);
                        break;
                    case Stat.AmmoCapacity:
                        int newAmmoCapacity = Mathf.RoundToInt(ChangeStatBy(curWeaponData.AmmoCapacity, curModifier.Type, curModifier.Amount));
                        curWeaponData.SetAmmoCapacity(newAmmoCapacity);
                        break;
                    case Stat.FireSpeed:
                        float newFireSpeed = ChangeStatBy(curWeaponData.FireSpeed, curModifier.Type, curModifier.Amount);
                        curWeaponData.SetFireSpeed(newFireSpeed);
                        break;
                }
            }

            OnPrimaryWeaponDataChanged?.Invoke();
        }

        // individual equip methods are for when the data that the passive is affecting gets updated as opposed to the passive itself
        private void EquipPassiveTool()
        {
            // reset tool data
            if (curToolData != null) Destroy(curToolData);
            curToolData = Instantiate(baseToolData);

            StatModifier[] modifiers = curPassive.Modifiers;
            for (int i = 0; i < modifiers.Length; i++)
            {
                StatModifier curModifier = modifiers[i];

                switch (curModifier.Stat)
                {
                    case Stat.ToolCooldown:
                        float newToolCooldown = ChangeStatBy(curToolData.Cooldown, curModifier.Type, curModifier.Amount);
                        curToolData.SetCooldown(newToolCooldown);
                        break;
                }
            }

            OnToolDataChanged?.Invoke();
        }

        private float ChangeStatBy(float ogAmount, ModificationType type, float changeAmount)
        {
            float newAmount = ogAmount;
            if (type == ModificationType.FlatChange)
            {
                newAmount += changeAmount;
            }
            else if (type == ModificationType.PercentChange)
            {
                newAmount += newAmount * changeAmount;
            }

            // if the stat doesnt change at all then log an error since like the whole point 
            if (newAmount == ogAmount)
            {
                Debug.LogError("Stat with amount: " + ogAmount + " and type " + type + " did not change, if the passive is changing the stat by nothing remove it.");
            }

            return newAmount;
        }

        // random fuckass cortuine to make it wait before doing the equip passive bs
        // this wont be needed come 
        private IEnumerator WaitBeforeEquipPassive()
        {
            yield return null;

            //if (basePlayerData != null) curPlayerData = Instantiate(basePlayerData);
            //else Debug.LogError("Base player data missing from the PlayerStats script.");
            // this call will happen in the shop/equip menu later on when we have those
            //EquipPassive(curPassive);

            EquipPassiveTool();
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Resets all the datas to base then updates each data with the new passive (it just calls EquipPassivePlayer, Gun and Tool)
        /// </summary>
        /// <param name="newPassive"></param>
        public void EquipPassive(PassiveObject newPassive)
        {
            curPassive = newPassive;

            EquipPassivePlayer();
            EquipPassivePrimaryWeapon();
            EquipPassiveTool();
        }

        /// <summary>
        /// Updates the current PrimaryWeapon data in PlayerStats.cs and then updates the changes that the currently equipped passive had on the gun to the new gun.
        /// Use this for when the players gun is changing and we need to reapply the current passive to the new gun
        /// </summary>
        /// <param name="newPrimaryWeapon"></param>
        public void SetPrimaryWeaponData(PrimaryWeapon newPrimaryWeapon)
        {
            baseWeaponData = newPrimaryWeapon;

            // requip passive afterwards to apply any passive stat changes to the now new and uncahnged gun but since gun is the only thing that changed we only need to reset and reupdate the gun. only if the current passive actually affects the weapon
            if (curPassive.WeaponStatsEdited)
            {
                EquipPassivePrimaryWeapon();
            }
        }

        /// <summary>
        /// Updates the current ToolData in the PlayerStats.cs then updates any chaanges that the currently equipped passive had on the tool to the new tool
        /// Use this for when the players tool is changing and we need to reapply the current passive to the new tool
        /// </summary>
        /// <param name="newToolData"></param>
        public void SetToolData(ToolData newToolData)
        {
            baseToolData = newToolData;

            if (curPassive.ToolStatsEdited)
            {
                EquipPassiveTool();
            }
        }

        /// <summary>
        /// Most likely this wont be needed as the PlayerData shouldn't be radically changing during runtime but just in case
        /// (does the same thing as SetToolData and SetWeaponData)
        /// </summary>
        /// <param name="newPlayerData"></param>
        public void SetPlayerData(PlayerData newPlayerData)
        {
            // probably not actually needed but its here ig
            basePlayerData = newPlayerData;

            if (curPassive.PlayerStatsEdited)
            {
                EquipPassivePlayer();
            }
        }

        /// <summary>
        /// For when an external script needs to access the PlayerData with the changes the passive applies
        /// </summary>
        /// <returns></returns>
        public PlayerData GetPlayerData()
        {
            return curPlayerData;
        }

        /// <summary>
        /// For when an external script needs to access the PrimaryWeaponData with the changes the passive applies
        /// </summary>
        /// <returns></returns>
        public PrimaryWeapon GetPrimaryWeaponData()
        {
            return curWeaponData;
        }

        /// <summary>
        /// For when an external script needs to access the ToolData with the changes the passive applies
        /// </summary>
        /// <returns></returns>
        public ToolData GetToolData()
        {
            return curToolData;
        }
        #endregion
    }
}
