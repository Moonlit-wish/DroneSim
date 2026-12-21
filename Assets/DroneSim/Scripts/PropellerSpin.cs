using UnityEngine;

public class PropellerSpin : MonoBehaviour
{
    [SerializeField] float spinSpeed = 1080.0f;
 
    Vector3 propllerAxis = new Vector3(0f, 1f, 0f);

    void Update()
    {
        transform.Rotate(propllerAxis* spinSpeed * Time.deltaTime);
    }
}
