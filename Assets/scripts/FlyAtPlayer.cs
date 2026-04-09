using UnityEngine;

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float projectileSpeed = 0.0f;
    Vector3 playerPosition;

    void Awake()
    {
        gameObject.SetActive(false);        
    }


    void Start()
    {
        playerPosition = player.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        moveToPlayer();
        DestroyWhenReached();

    }
    void moveToPlayer()
    {         //MoveTowards takes in (current pos, target pos , speed)

        transform.position = Vector3.MoveTowards(transform.position, playerPosition, projectileSpeed * Time.deltaTime);
    }

    void DestroyWhenReached()
    {
        if (transform.position == playerPosition)
        {
            Destroy(gameObject);  
        }
    }
}

