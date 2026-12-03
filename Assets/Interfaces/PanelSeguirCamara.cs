using UnityEngine;

public class PanelSeguirCamara : MonoBehaviour
{
    public Transform camaraJugador; // Arrastra aquí Main Camera

    private void Start()
    {
        if (camaraJugador == null && Camera.main != null)
            camaraJugador = Camera.main.transform;
    }

    private void LateUpdate()
    {
        if (camaraJugador == null) return;

        // Solo rota horizontalmente mirando hacia el jugador, sin cambiar su posición junto a la mesa
        Vector3 direccion = transform.position - camaraJugador.position;
        direccion.y = 0f;

        if (direccion.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direccion);
    }
}