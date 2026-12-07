using UnityEngine;

public class Rocket : MonoBehaviour
{
    [SerializeField] private Vector3 velocity;
    [SerializeField] private float thrust = 30f;
    [SerializeField] private float planetMass = 20f;
    [SerializeField] private Transform planet;

    private void FixedUpdate()
    {
        Vector3 direction = transform.position - planet.position;
        float distance = direction.magnitude;

        Vector3 gravity = (-planetMass / (distance * distance)) * direction.normalized;
        Vector3 engine = transform.right * thrust;

        velocity += (gravity + engine) * Time.fixedDeltaTime;
        transform.position += velocity * Time.fixedDeltaTime;
        transform.rotation = Quaternion.LookRotation(Vector3.forward, direction);
    }
}
