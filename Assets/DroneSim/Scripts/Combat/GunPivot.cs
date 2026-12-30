using UnityEngine;
using UnityEngine.InputSystem;

public class GunPivot : MonoBehaviour
{
    [SerializeField] Camera mainCamera;
    [SerializeField] RectTransform crosshair;
    [SerializeField] float maxDistance = 1000f;
    [SerializeField] LayerMask targetLayer;

   
    void LateUpdate()
    {
        Ray ray = mainCamera.ScreenPointToRay(
            crosshair.position
        );

        Vector3 targetPoint;

        if (Physics.Raycast(ray, out RaycastHit hit,
            maxDistance, targetLayer))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.GetPoint(maxDistance);
        }

        transform.LookAt(targetPoint);
    }
    void Start()
    {
        Cursor.visible = false;
    }
    void Update()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null) return;

        crosshair.position = mouse.position.ReadValue();
    }
}
