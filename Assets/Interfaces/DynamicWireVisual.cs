using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class DynamicWireVisual : MonoBehaviour
{
    [Header("Extremos del Cable")]
    public Transform startPlug; // Conector A
    public Transform endPlug;   // Conector B

    [Header("Apariencia del Cable")]
    [Tooltip("Cuánto cuelga el cable en el centro por gravedad")]
    public float sagAmount = 0.05f;
    [Range(5, 30)]
    public int segments = 15;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = segments;
    }

    private void LateUpdate()
    {
        if (startPlug == null || endPlug == null) return;

        Vector3 p0 = startPlug.position;
        Vector3 p2 = endPlug.position;

        // Punto medio desplazado hacia abajo para simular el peso del cable
        Vector3 midPoint = (p0 + p2) * 0.5f;
        midPoint.y -= sagAmount;

        // Dibuja una curva de Bézier cuadrática suave entre ambas puntas
        for (int i = 0; i < segments; i++)
        {
            float t = i / (float)(segments - 1);
            Vector3 position = CalculateQuadraticBezierPoint(t, p0, midPoint, p2);
            lineRenderer.SetPosition(i, position);
        }
    }

    private Vector3 CalculateQuadraticBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
    {
        float u = 1 - t;
        return (u * u * p0) + (2 * u * t * p1) + (t * t * p2);
    }
}