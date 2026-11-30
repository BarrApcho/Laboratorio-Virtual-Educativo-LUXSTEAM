using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DynamicCircuitSolver : MonoBehaviour
{
    [Header("Fuente y Carga Principal")]
    public CircuitComponent battery;
    public CircuitComponent bulb;

    [Header("Visuales del Foco")]
    public Light bulbLight;
    public Renderer bulbGlassRenderer;
    public Color glowColor = Color.yellow;
    public float glowIntensity = 3.5f;

    [Header("Eventos para NPC Guía")]
    public UnityEvent onCircuitClosed;
    public UnityEvent onCircuitOpened;

    private Material glassMat;
    private bool wasLit = false;

    private void Start()
    {
        if (bulbGlassRenderer != null)
            glassMat = bulbGlassRenderer.material;
    }

    private void Update()
    {
        if (battery == null || bulb == null) return;

        bool circuitClosed = CheckClosedCircuit();
        UpdateBulbState(circuitClosed);

        if (circuitClosed && !wasLit)
            onCircuitClosed?.Invoke();
        else if (!circuitClosed && wasLit)
            onCircuitOpened?.Invoke();

        wasLit = circuitClosed;
    }

    private bool CheckClosedCircuit()
    {
        if (battery.terminalA == null || battery.terminalB == null) return false;

        // Búsqueda en anchura (BFS) desde el Polo + (terminalA) hasta el Polo - (terminalB)
        Queue<CircuitTerminal> queue = new Queue<CircuitTerminal>();
        HashSet<CircuitTerminal> visited = new HashSet<CircuitTerminal>();
        bool passedThroughBulb = false;

        queue.Enqueue(battery.terminalA);
        visited.Add(battery.terminalA);

        while (queue.Count > 0)
        {
            CircuitTerminal current = queue.Dequeue();

            // 1. Revisar terminales de otras piezas que estén tocando este terminal
            foreach (var neighbor in current.connectedTerminals)
            {
                if (neighbor == null || visited.Contains(neighbor)) continue;

                // ¿Llegamos al Polo Negativo (-) de la batería?
                if (neighbor == battery.terminalB)
                {
                    if (passedThroughBulb) return true; // ¡Circuito cerrado pasando por el foco!
                    continue;
                }

                visited.Add(neighbor);
                queue.Enqueue(neighbor);
            }

            // 2. Cruzar internamente al otro extremo de la misma pieza (si conduce)
            CircuitComponent comp = current.parentComponent;
            if (comp != null && comp != battery && comp.CanConduct())
            {
                if (comp == bulb) passedThroughBulb = true;

                CircuitTerminal otherEnd = (current == comp.terminalA) ? comp.terminalB : comp.terminalA;
                if (otherEnd != null && !visited.Contains(otherEnd))
                {
                    visited.Add(otherEnd);
                    queue.Enqueue(otherEnd);
                }
            }
        }

        return false;
    }

    private void UpdateBulbState(bool isLit)
    {
        if (bulbLight != null)
            bulbLight.enabled = isLit;

        if (glassMat != null)
        {
            if (isLit)
            {
                glassMat.EnableKeyword("_EMISSION");
                glassMat.SetColor("_EmissionColor", glowColor * glowIntensity);
            }
            else
            {
                glassMat.SetColor("_EmissionColor", Color.black);
            }
        }
    }
}