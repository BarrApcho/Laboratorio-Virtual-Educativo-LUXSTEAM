using UnityEngine;

public class VRAvatarBody : MonoBehaviour
{
    [Header("Referencias")]
    public Transform headCamera;
    public Transform headBone;

    [Header("Rotación")]
    public Vector3 rotationOffset = new Vector3(-90f, 180f, 0f);
    public float turnSmoothness = 10f;
    public bool rotarConCamara = true; // Desmárcalo en el Inspector si tampoco quieres que gire

    private void Start()
    {
        if (headBone != null)
            headBone.localScale = Vector3.zero;
    }

    private void LateUpdate()
    {
        if (headCamera == null || !rotarConCamara) return;

        Vector3 flatForward = Vector3.ProjectOnPlane(headCamera.forward, Vector3.up);
        if (flatForward.sqrMagnitude < 0.001f)
            flatForward = Vector3.ProjectOnPlane(headCamera.up, Vector3.up);
        flatForward.Normalize();

        Quaternion targetRot = Quaternion.LookRotation(flatForward, Vector3.up) * Quaternion.Euler(rotationOffset);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * turnSmoothness);
    }
}