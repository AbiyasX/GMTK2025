using UnityEngine;

public class hitScript : MonoBehaviour
{
    public static hitScript instance;
    public float playerDamage = 10;
    private void Awake()
    {
        instance = this;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            BossManager.instance.TakeDamage(playerDamage);
        }
    }
}
