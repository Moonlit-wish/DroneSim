using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Shot : MonoBehaviour
{
    
    [SerializeField] Transform firePos;
    [SerializeField] float remain;
    [SerializeField] float rayDistance = 10f;
    [SerializeField] LayerMask targetLayer;
    CombatInput fire;
    
  
    
    void Update()
    {
        
        
        Ray ray = new Ray(transform.position, transform.forward);

        
        
        if (fire)
        {
 
            
            Debug.Log("사격 입력 감지");
            if (Physics.Raycast(ray, out RaycastHit hitInfo, rayDistance, targetLayer))
                {
                
                Debug.Log($"감지된 대상: {hitInfo.collider.name}, 맞은 좌표: {hitInfo.point}m");
                Debug.DrawRay(transform.position, transform.forward * hitInfo.distance, Color.green);
            }

            else
                    
            {
                Debug.Log("감지된 대상 없음");
                Debug.DrawRay(transform.position, transform.forward * rayDistance, Color.red);

            }
        }
        
    }

}
