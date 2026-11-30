using System.Collections.Generic;
using UnityEngine;

public class CircuitComponent : MonoBehaviour
{
    public enum ComponentType { Battery, Wire, Switch, Bulb }

    [Header("Configuración de la Pieza")]
    public ComponentType type = ComponentType.Wire;

    [Tooltip("Solo aplica si es Switch: indica si deja pasar corriente")]
    public bool isSwitchClosed = true;

    [Header("Terminales de esta pieza")]
    public CircuitTerminal terminalA; // En Batería: Polo Positivo (+)
    public CircuitTerminal terminalB; // En Batería: Polo Negativo (-)

    [HideInInspector] public bool isEnergized = false;

    // Permite alternar el interruptor al tocarlo o apretar el gatillo en VR
    public void ToggleSwitch()
    {
        if (type == ComponentType.Switch)
            isSwitchClosed = !isSwitchClosed;
    }

    // Devuelve si la corriente puede cruzar de un terminal al otro dentro de esta pieza
    public bool CanConduct()
    {
        if (type == ComponentType.Wire) return true;
        if (type == ComponentType.Switch) return isSwitchClosed;
        if (type == ComponentType.Bulb) return true;
        return false; // La batería no se puentea a sí misma
    }
}