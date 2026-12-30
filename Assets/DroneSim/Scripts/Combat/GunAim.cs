using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GunAim : MonoBehaviour
{
    [SerializeField] float aimDistance = 1000f;
    [SerializeField] RectTransform crosshair;

    void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        Camera cam = Camera.main;

        if (mouse == null || cam == null) return;

        Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());

        Vector3 target = ray.GetPoint(aimDistance);

        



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
