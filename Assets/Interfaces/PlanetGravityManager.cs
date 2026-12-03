using UnityEngine;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using TMPro;

public class PlanetGravityManager : MonoBehaviour
{
    [Header("Referencias del Jugador y Panel UI")]
    public XROrigin xrOrigin;
    public TeleportationProvider teleportationProvider;
    public Transform panelGravedad;
    [Tooltip("Posición relativa del panel respecto al punto de aterrizaje")]
    public Vector3 panelOffset = new Vector3(-0.75f, 1.15f, 0.85f);

    [Header("Anchors de cada Planeta")]
    public TeleportationAnchor anchorTierra;
    public TeleportationAnchor anchorLuna;
    public TeleportationAnchor anchorMarte;
    public TeleportationAnchor anchorOrbital;

    [Header("Interfaz UI")]
    public TextMeshProUGUI planetInfoText;

    private void Start()
    {
        if (anchorTierra != null)
            anchorTierra.teleporting.AddListener(_ => AlAterrizarEnPlaneta(anchorTierra, -9.81f, "Tierra (1G - 9.81 m/s²)"));
        if (anchorLuna != null)
            anchorLuna.teleporting.AddListener(_ => AlAterrizarEnPlaneta(anchorLuna, -1.62f, "Luna (0.16G - 1.62 m/s²)"));
        if (anchorMarte != null)
            anchorMarte.teleporting.AddListener(_ => AlAterrizarEnPlaneta(anchorMarte, -3.72f, "Marte (0.38G - 3.72 m/s²)"));
        if (anchorOrbital != null)
            anchorOrbital.teleporting.AddListener(_ => AlAterrizarEnPlaneta(anchorOrbital, 0f, "Estación Orbital (0G - Gravedad Cero)"));

        AlAterrizarEnPlaneta(anchorTierra, -9.81f, "Tierra (1G - 9.81 m/s²)");
    }

    public void ViajarATierra()  => TravelToPlanet(anchorTierra, -9.81f, "Tierra (1G - 9.81 m/s²)");
    public void ViajarALuna()    => TravelToPlanet(anchorLuna, -1.62f, "Luna (0.16G - 1.62 m/s²)");
    public void ViajarAMarte()   => TravelToPlanet(anchorMarte, -3.72f, "Marte (0.38G - 3.72 m/s²)");
    public void ViajarAOrbital() => TravelToPlanet(anchorOrbital, 0f, "Estación Orbital (0G - Gravedad Cero)");

    private void TravelToPlanet(TeleportationAnchor targetAnchor, float gravityY, string label)
    {
        AlAterrizarEnPlaneta(targetAnchor, gravityY, label);

        if (targetAnchor == null) return;

        if (teleportationProvider != null)
        {
            TeleportRequest request = new TeleportRequest
            {
                destinationPosition = targetAnchor.teleportAnchorTransform.position,
                destinationRotation = targetAnchor.teleportAnchorTransform.rotation,
                matchOrientation = MatchOrientation.TargetUpAndForward
            };
            teleportationProvider.QueueTeleportRequest(request);
        }
        else if (xrOrigin != null)
        {
            xrOrigin.MoveCameraToWorldLocation(targetAnchor.teleportAnchorTransform.position + Vector3.up * xrOrigin.CameraInOriginSpaceHeight);
        }
    }

    private void AlAterrizarEnPlaneta(TeleportationAnchor targetAnchor, float gravityY, string label)
    {
        Physics.gravity = new Vector3(0f, gravityY, 0f);

        foreach (Rigidbody rb in FindObjectsByType<Rigidbody>(FindObjectsSortMode.None))
        {
            if (!rb.isKinematic)
                rb.WakeUp();
        }

        if (planetInfoText != null)
            planetInfoText.text = "Destino: " + label;

        // Mueve el panel flotante junto al jugador en la nueva estación
        if (panelGravedad != null && targetAnchor != null)
        {
            Transform destino = targetAnchor.teleportAnchorTransform;
            panelGravedad.position = destino.TransformPoint(panelOffset);
            panelGravedad.rotation = Quaternion.LookRotation(panelGravedad.position - (destino.position + Vector3.up * 1.2f));
        }
    }
}