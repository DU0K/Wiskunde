using UnityEngine;

public class Gravity : MonoBehaviour
{
    [SerializeField] private int gravityForce;
    [SerializeField] private Transform Planet;

    private void Update()
    {
        Vector3 forceDirection = (transform.position - Planet.position).normalized;

        transform.position += forceDirection * gravityForce * Time.deltaTime;
    }
}
