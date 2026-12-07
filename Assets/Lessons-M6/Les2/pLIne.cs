using UnityEngine;

public class pLine : MonoBehaviour

{

    [SerializeField] LineRenderer lineRenderer;



    public Vector3 supportVector = new Vector3(0, 0, 0);

    public Vector3 directionVector = new Vector3(1, 2, 0);

    public float parameter;


    public Color lineColor = Color.white;


    void Start()

    {

        lineRenderer.startColor = lineColor;

        lineRenderer.endColor = lineColor;

    }


    void Update()

    {

        directionVector.Normalize();

        lineRenderer.SetPosition(0, supportVector - 20 * directionVector);

        lineRenderer.SetPosition(1, supportVector + 20 * directionVector);

    }





    public void SetColor(Color color)

    {

        lineRenderer.startColor = color;

        //lineRenderer.endColor = color;    }




    }
}