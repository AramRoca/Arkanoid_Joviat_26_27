using UnityEngine;

/// <summary>
/// Brick amb resistència (1, 2 o 3 impactes). Cada tipus té un color propi i,
/// a mesura que rep impactes, s'enfosqueix i hi apareixen esquerdes.
/// </summary>
public class Brick : MonoBehaviour
{
    public const int MaxResistance = 3;

    
    private static readonly Color[] TypeColors =
    {
        new Color(0.20f, 0.85f, 0.30f), 
        new Color(1.00f, 0.20f, 0.20f), 
        new Color(0.60f, 0.05f, 0.18f),
    };

    [SerializeField, Range(1, MaxResistance)] private int resistance = 1;

    private int hitsTaken;
    private bool broken;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer cracksRenderer;
    private Collider2D brickCollider;

    public int Resistance => resistance;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        brickCollider = GetComponent<Collider2D>();
        cracksRenderer = CreateCracksRenderer();
        UpdateVisuals();
    }

    public void Setup(int newResistance)
    {
        resistance = Mathf.Clamp(newResistance, 1, MaxResistance);
        hitsTaken = 0;
        UpdateVisuals();
    }
    public void SetPiercing(bool piercing) => brickCollider.isTrigger = piercing;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<Ball>() != null) TakeHit();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.GetComponent<Ball>() != null) Break();
    }

    private void TakeHit()
    {
        if (broken) return;

        hitsTaken++;
        if (hitsTaken >= resistance)
        {
            Break();
            return;
        }

        UpdateVisuals();
        AudioManager.Play(Sfx.BrickHit);
        GameManager.Instance?.OnBrickDamaged(this);
    }
    public void ForceBreak() => Break();

    private void Break()
    {
        
        if (broken) return;
        broken = true;

        AudioManager.Play(Sfx.BrickBreak);
        GameManager.Instance?.OnBrickDestroyed(this);
        Destroy(gameObject);
    }

    private void UpdateVisuals()
    {
        if (spriteRenderer == null) return;

        Color baseColor = TypeColors[resistance - 1];
        float damage = (float)hitsTaken / resistance;
        spriteRenderer.color = Color.Lerp(baseColor, Color.black, damage * 0.55f);

        if (cracksRenderer != null)
        {
            cracksRenderer.sprite = CrackSprites.Get(hitsTaken);
            cracksRenderer.enabled = hitsTaken > 0;
        }
    }

    private SpriteRenderer CreateCracksRenderer()
    {
        if (spriteRenderer == null || spriteRenderer.sprite == null) return null;

        GameObject cracks = new GameObject("Cracks");
        cracks.transform.SetParent(transform, false);

        SpriteRenderer sr = cracks.AddComponent<SpriteRenderer>();
        sr.sortingLayerID = spriteRenderer.sortingLayerID;
        sr.sortingOrder = spriteRenderer.sortingOrder + 1;
        sr.sprite = CrackSprites.Get(1);
        sr.enabled = false;

        // Ajustem l'esquerda perquè ocupi tot el brick.
        Vector2 brickSize = spriteRenderer.sprite.bounds.size;
        Vector2 crackSize = sr.sprite.bounds.size;
        cracks.transform.localScale = new Vector3(brickSize.x / crackSize.x, brickSize.y / crackSize.y, 1f);
        return sr;
    }
}
