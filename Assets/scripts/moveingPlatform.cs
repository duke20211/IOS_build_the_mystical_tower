using UnityEngine;

public class moveingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 3f;
    private Rigidbody rb;
    private Vector3 target;
    private void FixedUpdate()
    {
        Vector3 newPosition = Vector3.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);
        if (Vector3.Distance(rb.position, target) < 0.05f)
        {
            target = (target == pointA.position) ? pointB.position : pointA.position;
        }
    }
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        target = pointB.position;
    }
}
