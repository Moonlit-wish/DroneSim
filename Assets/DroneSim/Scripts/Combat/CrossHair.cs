using UnityEngine;

public class CrossHair : MonoBehaviour
{
    
    void Start()
    {
        
    }

   
    void Update()
    {
        Vector2 mousePos = Input.mousePosition;
        Debug.Log("마우스 위치" +  mousePos);
    }
}
