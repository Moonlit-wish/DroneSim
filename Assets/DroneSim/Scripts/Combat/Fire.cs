using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Fire : MonoBehaviour
{
    [SerializeField] GameObject bullet;

    InputAction fire;

    
    void Start()
    {
        fire = InputSystem.actions.FindAction("Combat/Fire", true);

    }

   void OnCollisionEnter(Collision collision)
    {
        Destroy(bullet);
    }
    
    
    void Update()
    {
        if (fire.activeValueType == typeof(InputAction))
        {
            
            Instantiate(bullet);
            bullet.transform.forward = transform.forward;
            
            
            Destroy(bullet);
        }
    }
}
