using UnityEngine;

namespace PlayerSystem
{
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] private PlayerData baseData;
        [SerializeField] private PassiveObject curPassive;

        // this data will get altered by the passive and is what the rest of the player system will get when accessing the players data
        private PlayerData curData;

        void Awake()
        {
            curData = Instantiate(baseData);
        }

        private void OnDestroy()
        {
            if (curData != null) Destroy(curData);
        }

        // the equipment manager will call this when the player equips a new passive
        public void EquipPassive(PassiveObject newPassive)
        {
            StatModifier[] modifiers = newPassive.Modifiers;
            for (int i = 0; i < modifiers.Length; i++)
            {
                StatModifier curModifier = modifiers[i];
                if (curModifier.Stat == Stat.MoveSpeed)
                {
                    float newMoveSpeed = ChangeStatBy(curData.MoveSpeed, curModifier.Type, curModifier.Amount);
                    curData.SetMoveSpeed(newMoveSpeed);
                }
                /*
                // player stuff
                MoveSpeed,
                Mass,
                Acceleration,
                Deceleration,
                MaxVelocity,
                Impulse,
                MaxHealth,
                reviveHealth,
                IframeDuration,
                DamageSpeedDecrease,

                // gun stuff
                Spread,
                ReloadSpeed,
                Recoil,
                AmmoCapacity,
                FireSpeed,
    
                // tool stuff
                ToolCooldown
                */
            }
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

        public PlayerData GetPlayerData()
        {
            return curData;
        }
    }
}
