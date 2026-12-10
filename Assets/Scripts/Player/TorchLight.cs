using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class TorchLight : MonoBehaviour
{
    [Header("Light shape")]
    [SerializeField] private float lightRadius = 4f;                    // world units (1 tile = 1 unit)
    [SerializeField, Range(0.05f, 1f)] private float softness = 0.4f;   // how much of the radius fades out
    [SerializeField] private float coverSize = 30f;                     // size of the dark square, must cover the screen
    [SerializeField, Range(0f, 1f)] private float darkness = 1f;        // 1 = pitch black outside the light

    [Header("Flicker")]
    [SerializeField] private float flickerAmount = 0.04f;
    [SerializeField] private float flickerSpeed = 6f;

    private const int TextureSize = 512;

    private void Awake()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sprite = BuildSprite();
        sr.sortingOrder = 100;   // draws above the tiles, zombies and player
    }

    private void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f) - 0.5f;
        transform.localScale = Vector3.one * (1f + noise * 2f * flickerAmount);
    }

    private Sprite BuildSprite()
    {
        Texture2D tex = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float clearRadius = lightRadius * (1f - softness);   // fully transparent inside this
        Color32[] pixels = new Color32[TextureSize * TextureSize];

        for (int y = 0; y < TextureSize; y++)
        {
            for (int x = 0; x < TextureSize; x++)
            {
                float wx = ((x + 0.5f) / TextureSize - 0.5f) * coverSize;
                float wy = ((y + 0.5f) / TextureSize - 0.5f) * coverSize;
                float dist = Mathf.Sqrt(wx * wx + wy * wy);

                float t = Mathf.InverseLerp(clearRadius, lightRadius, dist);
                t = t * t * (3f - 2f * t);   // smooth fade

                byte alpha = (byte)(t * darkness * 255f);
                pixels[y * TextureSize + x] = new Color32(0, 0, 0, alpha);
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        float pixelsPerUnit = TextureSize / coverSize;
        return Sprite.Create(tex, new Rect(0, 0, TextureSize, TextureSize), new Vector2(0.5f, 0.5f), pixelsPerUnit);
    }
}