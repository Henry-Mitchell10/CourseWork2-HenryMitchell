using UnityEngine;

public class Coin : MonoBehaviour
{
    public AudioClip coin;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Player player = collision.gameObject.GetComponent<Player>();
            player.coins += 1;
            player.PlaySFX(coin, 0.4f);
            Destroy(gameObject);
        }
    }
}
