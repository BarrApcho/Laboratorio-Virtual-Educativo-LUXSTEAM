using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class CircuitTerminal : MonoBehaviour
{
    [Tooltip("Pieza padre a la que pertenece este terminal")]
    public CircuitComponent parentComponent;

    // Lista de terminales de otras piezas que están tocando esta punta
    [HideInInspector] public List<CircuitTerminal> connectedTerminals = new List<CircuitTerminal>();

    private void Awake()
    {
        GetComponent<SphereCollider>().isTrigger = true;
        if (parentComponent == null)
            parentComponent = GetComponentInParent<CircuitComponent>();
    }

    private void OnTriggerEnter(Collider other)
    {
        CircuitTerminal otherTerminal = other.GetComponent<CircuitTerminal>();
        if (otherTerminal != null && otherTerminal != this && otherTerminal.parentComponent != parentComponent)
        {
            if (!connectedTerminals.Contains(otherTerminal))
                connectedTerminals.Add(otherTerminal);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        CircuitTerminal otherTerminal = other.GetComponent<CircuitTerminal>();
        if (otherTerminal != null && connectedTerminals.Contains(otherTerminal))
        {
            connectedTerminals.Remove(otherTerminal);
        }
    }
}