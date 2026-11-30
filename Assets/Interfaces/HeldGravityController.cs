using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using TMPro; // Si usas TextMeshPro para mostrar el valor

public class HeldGravityController : MonoBehaviour
{
    [Header("Interactores de las Manos")]
    [Tooltip("Arrastra aquí el Near-Far Interactor o Direct/Ray Interactor de tu mano izquierda y derecha")]
    public XRBaseInteractor[] handInteractors;

    [Header("Elementos de UI")]
    public Slider gravitySlider;
    public TextMeshProUGUI gravityValueText;
    public TextMeshProUGUI targetObjectText;

    private CustomGravityObject lastHeldObject;

    private void Start()
    {
        if (gravitySlider != null)
        {
            gravitySlider.minValue = -1f; // Permite gravedad invertida
            gravitySlider.maxValue = 2f;  // Hasta 2G (doble gravedad)
            gravitySlider.value = 1f;
            gravitySlider.onValueChanged.AddListener(SetGravityScale);
        }
        UpdateUI(1f, "Ningún objeto agarrado");
    }

    private void Update()
    {
        // Busca si alguna de las manos tiene un objeto agarrado actualmente
        CustomGravityObject currentHeld = GetCurrentlyHeldObject();

        if (currentHeld != null && currentHeld != lastHeldObject)
        {
            lastHeldObject = currentHeld;
            if (gravitySlider != null)
                gravitySlider.SetValueWithoutNotify(currentHeld.gravityScale);

            UpdateUI(currentHeld.gravityScale, currentHeld.gameObject.name);
        }
        else if (currentHeld == null && lastHeldObject != null)
        {
            // Mantiene la referencia del último objeto agarrado para poder ajustarlo justo antes o después de soltarlo
            UpdateUI(lastHeldObject.gravityScale, lastHeldObject.gameObject.name + " (Soltado)");
        }
    }

    private CustomGravityObject GetCurrentlyHeldObject()
    {
        foreach (var interactor in handInteractors)
        {
            if (interactor != null && interactor.hasSelection)
            {
                var interactable = interactor.firstInteractableSelected as MonoBehaviour;
                if (interactable != null)
                {
                    var customGrav = interactable.GetComponent<CustomGravityObject>();
                    if (customGrav == null)
                        customGrav = interactable.gameObject.AddComponent<CustomGravityObject>();

                    return customGrav;
                }
            }
        }
        return null;
    }

    // Llamado por el Slider o por los botones rápidos
    public void SetGravityScale(float newScale)
    {
        // Prioriza el objeto agarrado; si ya lo soltaste, modifica el último objeto tocado
        CustomGravityObject target = GetCurrentlyHeldObject() ?? lastHeldObject;

        if (target != null)
        {
            target.gravityScale = newScale;
            if (gravitySlider != null)
                gravitySlider.SetValueWithoutNotify(newScale);

            UpdateUI(newScale, target.gameObject.name);
        }
    }

    // Métodos públicos para asignar directamente en el evento OnClick() de botones UI
    public void SetZeroGravity() => SetGravityScale(0f);
    public void SetMoonGravity() => SetGravityScale(0.16f);
    public void SetEarthGravity() => SetGravityScale(1f);
    public void SetInvertedGravity() => SetGravityScale(-0.5f);

    private void UpdateUI(float scale, string objName)
    {
        if (gravityValueText != null)
            gravityValueText.text = $"Gravedad: {scale:F2} G ({scale * 9.81f:F1} m/s²)";
        if (targetObjectText != null)
            targetObjectText.text = $"Objetivo: {objName}";
    }
}