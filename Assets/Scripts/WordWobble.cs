using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WordWobble : MonoBehaviour
{
    private enum WobbleType
    {
        Bouncing,
        Wiggling
    }

    private void Awake()
    {
        tmp = GetComponent<TMP_Text>();
    }

    TMP_Text tmp;
    Mesh mesh;
    Vector3[] vertices;
    readonly List<TMP_CharacterInfo> charInfo = new();

    [SerializeField] WobbleType wobbleType;
    [SerializeField] float sineFrequency = 2;
    [SerializeField] float ampitude = 10;

    [SerializeField] bool hasMovingGradient;
    [SerializeField] Gradient gradient;
    [SerializeField] float gradientFrequency = 2;

    public Gradient Gradient
    {
        get { return gradient; }
        set { gradient = value; }
    }

    // Start is called before the first frame update
    void Start()
    {
        tmp.ForceMeshUpdate();

        //Debug.Log(tmp.textInfo.characterCount);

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
            Vector3 offset = Wobble(Time.time + (i*2));
            int index = charInfo[i].vertexIndex;

            if (hasMovingGradient)
            {
                colors[index] = gradient.Evaluate(Mathf.Repeat(Time.time + vertices[index].x * 0.001f, gradientFrequency));
                colors[index + 1] = gradient.Evaluate(Mathf.Repeat(Time.time + vertices[index + 1].x * 0.001f, gradientFrequency));
                colors[index + 2] = gradient.Evaluate(Mathf.Repeat(Time.time + vertices[index + 2].x * 0.001f, gradientFrequency));
                colors[index + 3] = gradient.Evaluate(Mathf.Repeat(Time.time + vertices[index + 3].x * 0.001f, gradientFrequency));
            }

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
        if (wobbleType == WobbleType.Bouncing)
        {
            return new Vector2(0, Mathf.Abs(Mathf.Sin(time * sineFrequency) * ampitude));
        }

        else return new Vector2(0, Mathf.Sin(time * sineFrequency) * ampitude);
    }
}