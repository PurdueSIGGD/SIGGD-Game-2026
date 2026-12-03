using UnityEngine;

public class BossFirePoint : MonoBehaviour
{
    private float cooldown = 0f;

    void Update()
    {
        if (cooldown > 0)
        {
            cooldown -= 1f * Time.deltaTime;
            if (cooldown <= 0)
            {
                GetComponentInParent<BossSection>().RemovePoint();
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
}
