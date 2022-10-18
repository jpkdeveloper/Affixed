using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class SpriteSpewer : MonoBehaviour
{
    [SerializeField]
    TMP_Text textPrefab;

    [SerializeField]
    float spawnTime = 3;

    [SerializeField]
    int spawnLimit = 10;

    List<GameObject> objectList = new();
    float spawnCounter;

    private void OnValidate()
    {
        spawnCounter = spawnTime;
    }

    // Update is called once per frame
    void Update()
    {
        spawnCounter -= Time.deltaTime;

        if (spawnCounter <= 0.0f && objectList.Count < spawnLimit)
        {
            Instantiate(textPrefab, transform);

            spawnCounter = spawnTime;
        }
    }
}
