using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    public float parallaxSpeed = 0.2f;
    public float autoScrollSpeed = 0f;

    private Transform player;
    private float spriteWidth;
    private Vector3 startPos;
    private float playerStartX;
    private float scrollOffset;

    void Start()
    {
        startPos = transform.position;

        HeroPlayer hero = FindFirstObjectByType<HeroPlayer>();
        if (hero != null)
        {
            player = hero.transform;
            playerStartX = player.position.x;
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            spriteWidth = sr.bounds.size.x;
            CreateCopy("LeftCopy2", -spriteWidth * 2f, sr, false);
            CreateCopy("LeftCopy", -spriteWidth, sr, true);
            CreateCopy("RightCopy", spriteWidth, sr, true);
            CreateCopy("RightCopy2", spriteWidth * 2f, sr, false);
        }
    }

    void CreateCopy(string copyName, float offsetX, SpriteRenderer original, bool mirror)
    {
        GameObject copy = new GameObject(copyName);
        copy.transform.SetParent(transform);
        copy.transform.localScale = Vector3.one;
        copy.transform.position = transform.position + new Vector3(offsetX, 0f, 0f);

        SpriteRenderer copySr = copy.AddComponent<SpriteRenderer>();
        copySr.sprite = original.sprite;
        copySr.flipX = mirror ? !original.flipX : original.flipX;
        copySr.sortingLayerID = original.sortingLayerID;
        copySr.sortingOrder = original.sortingOrder;
        copySr.color = original.color;
        copySr.sharedMaterial = original.sharedMaterial;
    }

    void LateUpdate()
    {
        if (spriteWidth <= 0f) return;

        scrollOffset += autoScrollSpeed * Time.deltaTime;
        float playerOffset = player != null ? (player.position.x - playerStartX) * -parallaxSpeed : 0f;

        float period = spriteWidth * 2f;
        float totalOffset = Mathf.Repeat(playerOffset + scrollOffset + spriteWidth, period) - spriteWidth;
        transform.position = new Vector3(startPos.x + totalOffset, startPos.y, startPos.z);
    }
}