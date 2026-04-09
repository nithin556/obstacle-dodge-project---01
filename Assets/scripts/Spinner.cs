using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] float x_rotateSpeed = 0;
    [SerializeField] float y_rotateSpeed = 0;
    [SerializeField] float z_rotateSpeed = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float x = x_rotateSpeed * Time.deltaTime;
        float y = y_rotateSpeed * Time.deltaTime;
        float z = z_rotateSpeed * Time.deltaTime;
        transform.Rotate(x, y, z);
    }
}
