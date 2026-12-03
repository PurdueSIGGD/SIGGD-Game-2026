using System;
using UnityEngine;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;

[CreateAssetMenu(fileName = "BossAttackRobotSpawn", menuName = "Data/BossAttackRobotSpawn")]
public class BossAttackRobotSpawn : BossAttack
{
    [field: SerializeField] private ProjectileScriptableObject Pso {get; set;}
    [field: SerializeField] private int[] Origin {get; set;} = new int[2] {0, 0};
    [field: SerializeField] private int ProjectileCount {get; set;} = 1;
    [field: SerializeField] private int Delay {get; set;} = 0;
    [field: SerializeField] private float InitAngle {get; set;} = 0f;
    [field: SerializeField] private float AngleOffset {get; set;} = 0f;
    [field: SerializeField] private float HOffset {get; set;} = 0f;
    [field: SerializeField] private GameObject robotPrefab;
    [field: SerializeField] private float dashTime {get; set;} = 0f; 
    override public async UniTask Shoot(GameObject bossObject, Vector3 position)
    {
        AudioManager.PlayOneShot(AudioEvents.Sound_Effects.Boss_1.Attacks.Boss_1_SpawnRobot);

        GameObject gameObject = new GameObject();
        gameObject.transform.position = new Vector3(position.x, position.y, 0);
        float newAngle = InitAngle * (float) Math.PI / 180;
        for (int i = 0; i < ProjectileCount; i++)
        {
            Vector2 angle = new Vector2((float) Math.Cos(newAngle), (float) Math.Sin(newAngle));
            GameObject robot = Instantiate(robotPrefab);
            robot.GetComponent<Robot>().InitRobot(Pso, gameObject.transform, angle, dashTime);
            newAngle = newAngle + AngleOffset * (float) Math.PI / 180;
            gameObject.transform.position = new Vector3(gameObject.transform.position.x + HOffset, position.y, 0);
            await UniTask.Delay(Delay);
        }
        Destroy(gameObject);
    }
}
