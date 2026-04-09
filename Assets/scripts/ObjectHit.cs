using UnityEngine;

public class ObjectHit : MonoBehaviour
{
    [SerializeField] private static Color hitColor = Color.red;
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Player")//if bumped by player then change color
        {
            GetComponent<MeshRenderer>().material.color = hitColor;
            gameObject.tag = "Hit";
        }
    }
}
