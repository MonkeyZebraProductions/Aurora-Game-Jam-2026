using System.Collections.Generic;
using UnityEngine;

public class MagneticLayerLooper : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MagneticLayer layerPrefab;
    [SerializeField] private ParticleController particle;

    [Header("Generation")]
    [SerializeField] private int activeLayerCount = 4;
    [SerializeField] private int totalLayers = 20;
    [SerializeField] private float startOffset = 5f;
    [SerializeField] private float spacing = 8f;
    [SerializeField] private float passedOffset = 1.5f;

    private readonly Queue<MagneticLayer> layers = new();

    private float lastLayerX;
    private int generatedLayers;
    private int passedLayers;

    public int PassedLayers => passedLayers;
    public int TotalLayers => totalLayers;

    private void Start()
    {
        lastLayerX = particle.transform.position.x
                     + startOffset - spacing;

        int initialCount = Mathf.Min(
            activeLayerCount,
            totalLayers
        );

        for (int i = 0; i < initialCount; i++)
        {
            MagneticLayer layer = Instantiate(
                layerPrefab,
                transform
            );

            layer.name = $"MagneticLayer_{i:00}";

            PlaceLayer(layer);
        }
    }

    private void FixedUpdate()
    {
        while (layers.Count > 0 &&
               particle.transform.position.x >
               layers.Peek().XPosition + passedOffset)
        {
            RecycleLayer();
        }
    }

    private void PlaceLayer(MagneticLayer layer)
    {
        lastLayerX += spacing;

        layer.Initialize(
            new Vector3(lastLayerX, 0f, 0f)
        );

        layers.Enqueue(layer);
        generatedLayers++;
    }

    private void RecycleLayer()
    {
        MagneticLayer layer = layers.Dequeue();

        passedLayers++;

        if (generatedLayers < totalLayers)
        {
            // Move the existing layer to the end
            PlaceLayer(layer);
        }
        else
        {
            layer.gameObject.SetActive(false);
        }

        if (passedLayers == totalLayers)
        {
            particle.StopMovement();
            Debug.Log("Minigame completed!");
        }
    }
}