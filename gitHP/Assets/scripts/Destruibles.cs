using UnityEngine;

public class Destruibles : MonoBehaviour
{
   private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("bird"))
        { 
        Destroy(gameObject);
        }
    }
}
