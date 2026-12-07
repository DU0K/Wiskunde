using UnityEngine;

public class M6Les1 : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private MeshFilter meshFilter;

    private Mesh mesh;

    private void Start()
    {
        mesh = new Mesh();
    }

    private void Update()
    {
        mesh.vertices = new Vector3[] { points[0].position, points[1].position, points[2].position };
        mesh.triangles = new int[] { 0, 1, 2 };
        mesh.RecalculateNormals();
        meshFilter.mesh = mesh;
    }
}
