using UnityEngine;

public class Follower : MonoBehaviour
{
    public Transform thingToFollow;
    public Vector3 offset;
    public float speed = 1f;
    void Update()
    {
        if(Vector3.Distance(transform.position, thingToFollow.position + offset) > 0.01f)
        {
            if(speed > 0)
            {
                transform.position = Vector3.Lerp(transform.position, thingToFollow.position + offset,
                Time.deltaTime * speed);
            }
            else
            {
                transform.position = thingToFollow.position + offset;
            }
        }
    }
}
