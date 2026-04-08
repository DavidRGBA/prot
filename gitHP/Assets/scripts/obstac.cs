using UnityEngine;

public class obstac : MonoBehaviour
{

    public SpriteRenderer obst;
    Rigidbody2D obstaculo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        obstaculo = collision.gameObject.GetComponent<Rigidbody2D>();
        obstaculo.AddForce(new Vector2(Random.Range(3f, 5f), Random.Range(3f, 5f)), ForceMode2D.Impulse);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
