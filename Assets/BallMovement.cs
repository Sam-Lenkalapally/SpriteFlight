using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private AudioSource sfxBounce;

    private int bounceCount = 0;

    
    void Start()
    {   rb = GetComponent<Rigidbody2D>();
        sfxBounce = GetComponent<AudioSource>();

        Vector2 direction = new Vector2(1, 1).normalized;
    rb.linearVelocity = direction * speed;      
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Border"))
        {
            bounceCount++;
            Debug.Log(gameObject.name + "bounces" + bounceCount);
            sfxBounce.Play();
            ScoreManager.Instance.AddPoint();
        }
        
    }
}
