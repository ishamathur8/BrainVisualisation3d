using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using static System.Net.Mime.MediaTypeNames;

public class TckLoader : MonoBehaviour
{
    public string tractFileName = "AF_L.tck";

    public Material lineMaterial;

    public float scale = 0.3f;

    public int maxFibers = 500;

    private List<GameObject> spawnedLines =
        new List<GameObject>();

    void Start()
    {
        LoadTract(tractFileName);
    }

    public void LoadTract(string fileName)
    {
        StartCoroutine(
            LoadTckCoroutine(fileName)
        );
    }

    IEnumerator LoadTckCoroutine(string fileName)
    {
        tractFileName = fileName;

        ClearOldFibers();

        string path = Path.Combine(
            UnityEngine.Application.streamingAssetsPath,
            "Tracts",
            tractFileName
        );

        UnityWebRequest www =
            UnityWebRequest.Get(path);

        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            UnityEngine.Debug.LogError(
                "TCK load failed: " + www.error
            );

            yield break;
        }

        byte[] bytes = www.downloadHandler.data;

        int offset = FindDataOffset(bytes);

        List<Vector3> currentFiber =
            new List<Vector3>();

        int fiberCount = 0;

        for (int i = offset;
             i < bytes.Length - 12;
             i += 12)
        {
            float x =
                System.BitConverter.ToSingle(bytes, i);

            float y =
                System.BitConverter.ToSingle(bytes, i + 4);

            float z =
                System.BitConverter.ToSingle(bytes, i + 8);

            if (float.IsNaN(x) ||
                float.IsNaN(y) ||
                float.IsNaN(z))
            {
                if (currentFiber.Count > 1)
                {
                    CreateFiber(currentFiber);

                    fiberCount++;

                    if (fiberCount >= maxFibers)
                        break;
                }

                currentFiber =
                    new List<Vector3>();

                continue;
            }

            Vector3 point =
                new Vector3(x, z, -y) * scale;

            currentFiber.Add(point);
        }

        UnityEngine.Debug.Log(
            "Loaded fibers: " + fiberCount
        );
    }

    int FindDataOffset(byte[] bytes)
    {
        string text =
            System.Text.Encoding.ASCII.GetString(bytes);

        int index = text.IndexOf("END");

        return index + 4;
    }

    void CreateFiber(List<Vector3> points)
    {
        GameObject fiber =
            new GameObject("Fiber");

        fiber.transform.parent = transform;

        LineRenderer lr =
            fiber.AddComponent<LineRenderer>();

        lr.material =
            new Material(lineMaterial);

        lr.positionCount =
            points.Count;

        lr.SetPositions(points.ToArray());

        lr.startWidth = 0.15f;
        lr.endWidth = 0.15f;

        lr.useWorldSpace = false;

        lr.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        lr.receiveShadows = false;

        lr.textureMode =
            LineTextureMode.Stretch;

        lr.alignment =
            LineAlignment.View;

        lr.numCapVertices = 4;
        lr.numCornerVertices = 4;

        Vector3 dir =
            (points[points.Count - 1] -
             points[0]).normalized;

        Color c = new Color(
            Mathf.Abs(dir.x),
            Mathf.Abs(dir.y),
            Mathf.Abs(dir.z)
        );

        lr.startColor = c;
        lr.endColor = c;

        spawnedLines.Add(fiber);
    }

    void ClearOldFibers()
    {
        foreach (GameObject g in spawnedLines)
        {
            Destroy(g);
        }

        spawnedLines.Clear();
    }
}