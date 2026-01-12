using UnityEngine;

public class Coin : MonoBehaviour
{
    public float speedBonus = 3f;
    public float duration = 3f;

    private bool used;
    private Collider2D col;
    private SpriteRenderer sr;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;

        var player = other.GetComponentInParent<PlayerController2D>();
        if (player == null) return;

        used = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayPowerUp();

        player.AddSpeedBoost(speedBonus, duration);

        // Dispare vizual + nu mai poate fi folosit
        if (sr != null) sr.enabled = false;
        if (col != null) col.enabled = false;

        Invoke(nameof(DisableSelf), 0.05f);
    }

    private void DisableSelf()
    {
        gameObject.SetActive(false);
    }
}











