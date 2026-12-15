using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public int Health { get; private set; } = 5;

    private void OnTriggerEnter(Collider collision)
    {
        Debug.Log("COLLIDING: PLAYER");
        if (collision.gameObject.CompareTag("Enemy"))
        {
            AudioManager.instance.PlayHit();
            Destroy(collision.gameObject);
            TakeDamage();
        }
    }

    public void TakeDamage()
    {
        Health--;
        if (Health == 0)
        {
            GameManager.instance.GameOver();
        }
    }

    public void Reset()
    {
        Health = 5;
    }
}
