using UnityEngine;
using UnityEngine.UI;

namespace EverywhereAtTheEndOfTime.Components;

public class Static : MonoBehaviour
{
    private RawImage rawImage = default!;
    private Texture2D staticTexture = default!;
    private Color[] pixels = default!;
    private int resolution = 256;

    void Awake()
    {
        rawImage = GetComponent<RawImage>();

        staticTexture = new Texture2D(resolution, resolution, TextureFormat.RGB24, false);
        staticTexture.filterMode = FilterMode.Point;

        rawImage.texture = staticTexture;
        pixels = new Color[resolution * resolution];
    }

    void Update()
    {
        for (int i = 0; i < pixels.Length; i++)
        {
            float noise = Random.value;
            pixels[i] = new Color(noise, noise, noise, 1f);
        }

        staticTexture.SetPixels(pixels);
        staticTexture.Apply();
    }

    void OnDestroy()
    {
        if (staticTexture != null)
        {
            Destroy(staticTexture);
        }
    }
}
