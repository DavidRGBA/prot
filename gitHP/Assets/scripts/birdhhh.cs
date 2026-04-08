using UnityEngine;

public class birdhhh : MonoBehaviour


{
    Rigidbody2D rb;

    public string muro;
    
    float fuerzaY;
    float fuerzaX;
    public float MaxFuerza = 12;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false;
        rb.freezeRotation = true;
    
    }


    // Update is called once per frame
    void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            fuerzaY = fuerzaY + 1.5f;
        }
        if (UnityEngine.InputSystem.Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            fuerzaY = fuerzaY - 1.5f;
        }


        if (UnityEngine.InputSystem.Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            fuerzaX = fuerzaX - 1.5f;
        }

        if (UnityEngine.InputSystem.Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            fuerzaX = fuerzaX + 1.5f;

        }


        if (fuerzaX <=0)
        { 
            fuerzaX = 0; 
        }

        if (fuerzaY <= 0)
        {
            fuerzaY = 0;
        }

        Vector2 fuerza = new Vector2(fuerzaX, fuerzaY);
         fuerza = Vector2.ClampMagnitude(fuerza, MaxFuerza);
        fuerzaX = fuerza.x;
        fuerzaY = fuerza.y;

        if (UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.simulated = true;
            rb.AddForce(new Vector2(fuerzaX, fuerzaY), ForceMode2D.Impulse);
            fuerzaY = 0;
            fuerzaX = 0;

        }






    }
}
