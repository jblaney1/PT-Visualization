using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class KinectRenderer : MonoBehaviour
{
    [Tooltip("This many vertices in the mesh will be rendered.")]
    [SerializeField] int maxMeshSize = 21846; // Max of 65535

    [Tooltip("Each point cloud point will be a square with side length this big.")]
    [SerializeField] float pointSize = 0.007f;

    // TODO: This is not being used
    [Tooltip("1 in this many points is rendered. A higher value will make rendering faster.")]
    [SerializeField] int pointSpacing = 1;

    [Tooltip("Choose point cloud material with custom shader.")]
    [SerializeField] Material pointCloudMaterial;

    // Start is called before the first frame update
    void Start()
    {
        pointCloudMaterial.SetFloat("_PointSize", pointSize * transform.localScale.x);
    }

    public void UpdateRendering(int camID, int points, byte[] rgb, short[] xyz)
    {
        // When the object is resized, the points should be resized proportionally
        // Optional TODO: Make the point size a function of pointSpacing
        pointCloudMaterial.SetFloat("_PointSize", pointSize * transform.localScale.x);

        // Find number of points to render
        points = Mathf.Min(points, maxMeshSize);

        // Initialize vectors of size maxMeshSize 
        // (there are errors if Mesh.vertices and Mesh.colors lengths change each time)
        Vector3[] meshPoints = new Vector3[maxMeshSize];
        int[] meshIndices = new int[maxMeshSize];
        Color32[] meshColors = new Color32[maxMeshSize];


        for (int i = 0; i < points; i=i+pointSpacing)
        {
            meshIndices[i] = i;

            // Convert from short integers (mm) to floating point (m)
            float x = xyz[3 * i] / 1000f;
            float y = xyz[3 * i + 1] / 1000f;
            float z = xyz[3 * i + 2] / 1000f;
            Vector3 pos = new Vector3(x, y, z);
            meshPoints[i] = pos;

            // Use raw byte data for improved performance
            meshColors[i] = new Color32(rgb[3 * i], rgb[3 * i+1], rgb[3 * i+2],(byte)255);
        }

        // Update mesh
        Mesh meshTemp = transform.GetChild(camID).GetComponent<MeshFilter>().mesh;
        meshTemp.vertices = meshPoints;
        meshTemp.colors32 = meshColors;
        meshTemp.SetIndices(meshIndices, MeshTopology.Points, 0);
        transform.GetChild(camID).GetComponent<MeshFilter>().mesh = meshTemp;

    }
}
