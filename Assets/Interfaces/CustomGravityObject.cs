using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CustomGravityObject : MonoBehaviour
{
    [Tooltip("1 = Tierra (9.81 m/s²), 0.16 = Luna, 0 = Gravedad Cero, -1 = Invertida")]
    public float gravityScale = 1f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // Desactivamos la gravedad estándar para controlarla manualmente
        rb.useGravity = false;
    }

    private void FixedUpdate()
    {
        // Aplica la aceleración de gravedad escalada de forma constante (independiente de la masa)
        Vector3 gravity = Physics.gravity * gravityScale;
        rb.AddForce(gravity, ForceMode.Acceleration);
    }
}