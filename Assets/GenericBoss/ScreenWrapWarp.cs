using UnityEngine;
public class ScreenWrapWarp : MonoBehaviour
{
    private float teleportWidth;
    [SerializeField] private bool rightSide;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("CalcWidth", Time.deltaTime);
    }

    private void CalcWidth()
    {
        teleportWidth = GenericBoss.Instance.bossSectionsCount * GenericBoss.Instance.sectionSize.x;
        Vector3 position = gameObject.transform.position;
        if (rightSide) {
            gameObject.transform.position = new Vector3(teleportWidth / 2, position.y, position.z);
        } 
        else
        {
            gameObject.transform.position = new Vector3(-teleportWidth / 2, position.y, position.z);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        float velocityX = collision.attachedRigidbody.linearVelocityX;
        Vector3 position = collision.gameObject.transform.position;
        if (rightSide && velocityX > 0)
        {
            collision.gameObject.transform.position = new Vector3(position.x - teleportWidth, position.y, position.z);
        } 
        else if (!rightSide && velocityX < 0)
        {
            collision.gameObject.transform.position = new Vector3(position.x + teleportWidth, position.y, position.z);
        }
    }
}
