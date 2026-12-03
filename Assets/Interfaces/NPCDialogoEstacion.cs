using UnityEngine;
using TMPro;

public class NPCDialogoEstacion : MonoBehaviour
{
    [Header("UI del Globo de Diálogo")]
    public Transform canvasDialogo; // Arrastra aquí Canvas_Dialogo
    public TextMeshProUGUI textoDialogo;
    public Transform camaraJugador; // Arrastra aquí Main Camera

    [Header("Líneas de explicación de este planeta")]
    [TextArea(2, 4)]
    public string[] dialogos;

    private int indiceActual = 0;

    private void Start()
    {
        if (camaraJugador == null && Camera.main != null)
            camaraJugador = Camera.main.transform;

        if (dialogos != null && dialogos.Length > 0 && textoDialogo != null)
            textoDialogo.text = dialogos[0];
    }

    private void LateUpdate()
    {
        // Hace que el globo de texto mire siempre hacia el jugador sin inclinarse
        if (canvasDialogo != null && camaraJugador != null)
        {
            Vector3 direccion = canvasDialogo.position - camaraJugador.position;
            direccion.y = 0f;
            if (direccion.sqrMagnitude > 0.001f)
                canvasDialogo.rotation = Quaternion.LookRotation(direccion);
        }
    }

    // Conecta este método al evento OnClick() del botón "Siguiente"
    public void SiguienteDialogo()
    {
        if (dialogos == null || dialogos.Length == 0 || textoDialogo == null) return;

        indiceActual = (indiceActual + 1) % dialogos.Length;
        textoDialogo.text = dialogos[indiceActual];
    }
}