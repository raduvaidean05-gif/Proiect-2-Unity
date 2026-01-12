using UnityEngine;

public class Trophy : MonoBehaviour
{
    private bool used;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;

        var player = other.GetComponentInParent<PlayerController2D>();
        if (player == null) return;

        used = true;

        // opreste controlul fara "moarte"
        player.enabled = false;

        if (GameManager.Instance != null)
            GameManager.Instance.TriggerWin();
    }
}

