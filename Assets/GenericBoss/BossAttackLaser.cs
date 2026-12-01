using System;
using UnityEngine;
using Cysharp.Threading.Tasks;

[CreateAssetMenu(fileName = "BossAttackLaser", menuName = "Data/BossAttackLaser")]
public class BossAttackLaser : BossAttack
{
    [field: SerializeField] private Vector3 Origin {get; set;} = Vector3.zero;
    [field: SerializeField] private float Length {get; set;}
    [field: SerializeField] private float LeftAngle {get; set;}
    [field: SerializeField] private float RightAngle {get; set;}
    [field: SerializeField] private float Damage {get; set;}
    [field: SerializeField] private float Lifetime {get; set;}
    [field: SerializeField] private GameObject Laser {get; set;}


    override public async UniTask Shoot(GameObject bossObject, Vector3 position)
    {
        AudioManager.PlayOneShot(AudioEvents.Sound_Effects.Boss_1.Attacks.Boss_1_Laser);
        
        GameObject laserL = Instantiate(Laser, position, Quaternion.identity);
        laserL.GetComponent<Laser>().InitLaser(Length, LeftAngle, position, Damage, Lifetime);
        GameObject laserR = Instantiate(Laser, position, Quaternion.identity);
        laserR.GetComponent<Laser>().InitLaser(Length, RightAngle, position, Damage, Lifetime);
    }
}
