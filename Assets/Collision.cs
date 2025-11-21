using UnityEngine;

public class Collision : MonoBehaviour
{
    public Material lineMaterial;
    public float cubeSize = 0.5f;
    public float gravity = -9.8f;

    Vector3 cubePos = new Vector3(0, 3, 5); 
    float cubeVelocity = 0;

    Box3 cube, platform;

    Color cubeColor = Color.white;

    void Start()
    {
        platform = new Box3(
            new Vector3(-5, -2, 4),  
            new Vector3( 5, -1, 6)   
        );
    }

    void Update()
    {
        cubeVelocity += gravity * Time.deltaTime;
        cubePos.y += cubeVelocity * Time.deltaTime;

        cube = new Box3(
            cubePos - Vector3.one * cubeSize,
            cubePos + Vector3.one * cubeSize
        );

        if (cube.Collides(platform))
        {
            cubePos.y = platform.max.y + cubeSize;
            cubeVelocity = 0;
            cubeColor = Color.green;
        }
        else
        {
            cubeColor = Color.white;
        }
    }

    void OnPostRender()
    {
        if (lineMaterial == null) 
        {
            Debug.Log("No Material pls add");
            return;
        }

        lineMaterial.SetPass(0);

        GL.PushMatrix();
        GL.Begin(GL.LINES);

        DrawBox(cubePos, new Vector3(cubeSize, cubeSize, cubeSize), cubeColor);

        Vector3 halfSize = (platform.max - platform.min) / 2f;
        DrawBox(platform.Center, halfSize, Color.gray);

        GL.End();
        GL.PopMatrix();
    }

    void DrawBox(Vector3 center, Vector3 half, Color col)
    {
        GL.Color(col);

        Vector3[] v = new Vector3[8];
        v[0] = center + new Vector3(-half.x, -half.y, -half.z);
        v[1] = center + new Vector3( half.x, -half.y, -half.z);
        v[2] = center + new Vector3( half.x,  half.y, -half.z);
        v[3] = center + new Vector3(-half.x,  half.y, -half.z);

        v[4] = center + new Vector3(-half.x, -half.y,  half.z);
        v[5] = center + new Vector3( half.x, -half.y,  half.z);
        v[6] = center + new Vector3( half.x,  half.y,  half.z);
        v[7] = center + new Vector3(-half.x,  half.y,  half.z);

        Vector3[] p = new Vector3[8];
        for (int i = 0; i < 8; i++)
        {
            float s = PerspectiveCamera.Instance.GetPerspective(v[i].z);
            p[i] = new Vector3(v[i].x * s, v[i].y * s, 0);
        }

        DrawEdge(p, 0, 1); DrawEdge(p, 1, 2); DrawEdge(p, 2, 3); DrawEdge(p, 3, 0);
        DrawEdge(p, 4, 5); DrawEdge(p, 5, 6); DrawEdge(p, 6, 7); DrawEdge(p, 7, 4);
        DrawEdge(p, 0, 4); DrawEdge(p, 1, 5); DrawEdge(p, 2, 6); DrawEdge(p, 3, 7);
    }

    void DrawEdge(Vector3[] v, int a, int b)
    {
        GL.Vertex(v[a]);
        GL.Vertex(v[b]);
    }

    public struct Box3
    {
        public Vector3 min;
        public Vector3 max;

        public Box3(Vector3 min, Vector3 max)
        {
            this.min = min;
            this.max = max;
        }

        public Vector3 Center => (min + max) * 0.5f;

        public bool Collides(Box3 o)
        {
            return (min.x <= o.max.x && max.x >= o.min.x) &&
                   (min.y <= o.max.y && max.y >= o.min.y) &&
                   (min.z <= o.max.z && max.z >= o.min.z);
        }
    }
}