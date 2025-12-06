using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ShipController : MonoBehaviour
{
    public float thrustForce = 10f;
    public float lateralForce = 5f;
    public Renderer thrusterRenderer;
    public Color activeColor = Color.yellow;

    private Rigidbody2D rb;
    private Color originalColor;
    private float moveInput;
    private bool isThrusting;

    public GameObject ventanaVictoria; 

    public Rigidbody2D rbCarga; 

void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // 1. Congelar la Nave
        rb.gravityScale = 0; 
        
        // 2. Congelar la Carga (Si conectaste la variable)
        if (rbCarga != null)
        {
            rbCarga.gravityScale = 0;
        }
    }

    void FixedUpdate()
    {
        if (isThrusting)
            rb.AddForce(Vector2.up * thrustForce);
        rb.AddForce(Vector2.right * moveInput * lateralForce);
    }

 public void OnThrust(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isThrusting = true;
            
            // --- AQUÍ DESPERTAMOS TODO EL JUEGO ---

            // 1. Despertar la Nave
            if (rb.gravityScale == 0) rb.gravityScale = 1;

            // 2. Despertar la Carga (para que empiece a pesar)
            if (rbCarga != null && rbCarga.gravityScale == 0)
            {
                rbCarga.gravityScale = 1;
            }

            // (Aquí sigue tu código del cambio de color...)
            if (thrusterRenderer != null) thrusterRenderer.material.color = activeColor;
        }

        if (context.canceled)
        {
            isThrusting = false;
            if (thrusterRenderer != null) thrusterRenderer.material.color = originalColor;
        }
    }
    public void OnSteer(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<float>();
    }

    public async void RestartGameAsync()
    {
        await Awaitable.WaitForSecondsAsync(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Update()
    {
        if (transform.position.y < -10)
            RestartGameAsync();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstaculo"))
        {
            RestartGameAsync();
        }

        if (collision.gameObject.CompareTag("Meta"))
    {
        Debug.Log("¡GANASTE!"); 

        if (ventanaVictoria != null) 
        {
            ventanaVictoria.SetActive(true);
        }

        rb.linearVelocity = Vector2.zero; 
        rb.gravityScale = 0;        
        this.enabled = false;       
    }
    }

    
}
