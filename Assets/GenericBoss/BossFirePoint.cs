using UnityEngine;

public class BossFirePoint : MonoBehaviour
{
    private float cooldown = 0f;
    private BossSection section;

    void Update()
    {
        if (cooldown > 0)
        {
            cooldown -= 1f * Time.deltaTime;
            if (cooldown <= 0)
            {
                section.RemovePoint();
            }
        }
    }

    public void SetCooldown(float cooldown)
    {
        this.cooldown = cooldown;
    }

    public float GetCooldown()
    {
        return cooldown;
    }

    private void Start()
    {
        section = GetComponentInParent<BossSection>();
    }

    public BossSection GetBossSection()
    {
        return section;
    }
}
