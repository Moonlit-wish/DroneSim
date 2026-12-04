using UnityEngine;

public class PropellerSpin : MonoBehaviour
{
    [SerializeField] float spinSpeed = 1080.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    
    Vector3 propllerAxis = new Vector3(0f, 1f, 0f);

    
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(propllerAxis* spinSpeed * Time.deltaTime);
    }
}
