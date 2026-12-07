using UnityEngine;

public class Les4 : MonoBehaviour
{
    [SerializeField] private Transform Sun;
    [SerializeField] private float speed = 2f;

    private float radius;
    private float angle;

    private void Start()
    {
        radius = Vector2.Distance(transform.position, Sun.position);
        Vector2 offset = transform.position - Sun.position;
        angle = Mathf.Atan2(offset.y, offset.x);
    }

    private void Update()
    {
        angle += speed * Time.deltaTime;

        float x = Sun.position.x + Mathf.Cos(angle) * radius;
        float y = Sun.position.y + Mathf.Sin(angle) * radius;

        transform.position = new Vector3(x, y, 0);
    }
}
