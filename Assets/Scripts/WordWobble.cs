using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WordWobble : MonoBehaviour
{
    public TMP_Text tmp;
    public float sineSpeed = 2;
    public float cosSpeed = 2;

    Mesh mesh;

    Vector3[] vertices;
    readonly List<TMP_CharacterInfo> charInfo = new();

    public Gradient gradient;

    // Start is called before the first frame update
    void Start()
    {
        tmp.ForceMeshUpdate();

        Debug.Log(tmp.textInfo.characterCount);

        for (int i = 0; i < tmp.textInfo.characterCount; i++)
        {
            charInfo.Add(tmp.textInfo.characterInfo[i]);
        }


        //for (int i = 0; i < charInfo.Count; i++)
        //{
        //    Debug.Log(charInfo[i].vertexIndex);
        //}

    }

    // Update is called once per frame
    void Update()
    {
        tmp.ForceMeshUpdate();
        mesh = tmp.mesh;
        vertices = mesh.vertices;

        Color[] colors = mesh.colors;

        for (int i = 0; i < charInfo.Count; i++)
        {
            Vector3 offset = Wobble(Time.time + i);

            int index = charInfo[i].vertexIndex;

            colors[index] = gradient.Evaluate(Mathf.Repeat(Time.time + vertices[index].x * 0.001f, 2f));
            colors[index + 1] = gradient.Evaluate(Mathf.Repeat(Time.time + vertices[index + 1].x * 0.001f, 2f));
            colors[index + 2] = gradient.Evaluate(Mathf.Repeat(Time.time + vertices[index + 2].x * 0.001f, 2f));
            colors[index + 3] = gradient.Evaluate(Mathf.Repeat(Time.time + vertices[index + 3].x * 0.001f, 2f));

            vertices[index] += offset;
            vertices[index + 1] += offset;
            vertices[index + 2] += offset;
            vertices[index + 3] += offset;
        }


        mesh.vertices = vertices;
        mesh.colors = colors;
        tmp.canvasRenderer.SetMesh(mesh);
    }

    Vector2 Wobble(float time)
    {
        return new Vector2(Mathf.Sin(time * sineSpeed), Mathf.Cos(time * cosSpeed));
    }
}