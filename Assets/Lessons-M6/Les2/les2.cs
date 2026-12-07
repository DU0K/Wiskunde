using System.IO.Pipes;
using UnityEngine;

public class les2 : MonoBehaviour
{
    [SerializeField] Transform[] points;
    [SerializeField] GameObject Ball;

    [SerializeField] Matrix3x3 matrix;
    [SerializeField] pLine line;
    [SerializeField] GVector[] vectors;
    Vector3 dirVector;


    Vector3 velocity = new Vector3(4, 3, 0);

    Vector2 minScreen, maxScreen;

    void Start()
    {
        minScreen = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, 0));
        maxScreen = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
    }


    void Update()
    {
        Ball.transform.position += velocity * Time.deltaTime;
        if (Ball.transform.position.x < minScreen.x || Ball.transform.position.x > maxScreen.x)
        {
            velocity.x *= -1;
        }
        if (Ball.transform.position.y < minScreen.y || Ball.transform.position.y > maxScreen.y)
        {
            velocity.y *= -1;
        }

        line.supportVector = points[0].position;
        line.directionVector = points[1].position - points[0].position;
        dirVector = line.directionVector;


        matrix = new Matrix3x3(points[0].position.x, points[0].position.y, 1,
                               points[1].position.x, points[1].position.y, 1,
                               Ball.transform.position.x, Ball.transform.position.y, 1);

        Debug.Log(matrix.Determinant());
        if (matrix.Determinant() <= 0)
        {

            Vector2 normal = new Vector2(-dirVector.y, dirVector.x);
            Vector2 ReflectDirection = Vector2.Reflect(velocity, normal.normalized);
            velocity = ReflectDirection;
        }




    }
}