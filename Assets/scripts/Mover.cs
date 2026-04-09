using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] float moveSpeed = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PrintInstructions();
    }

    // Update is called once per frame
    void Update()//for every frame
    {
        MovePlayer();
    }

    void PrintInstructions()
    {
        Debug.Log("Welcome to the Game !");
    }

    void MovePlayer()
    {
        float x_speed = Input.GetAxis("Horizontal") * (Time.deltaTime) * moveSpeed;
        float y_speed = 0.0f;
        float z_speed = Input.GetAxis("Vertical") * (Time.deltaTime)* moveSpeed;

        transform.Translate(x_speed, y_speed, z_speed);
    }
}
