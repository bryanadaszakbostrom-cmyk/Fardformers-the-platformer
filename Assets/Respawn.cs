using UnityEngine;

public class Respawn : MonoBehaviour
{
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Deathzone"))
        {
            transform.position = startPosition;
        }
    }
}

// Frame counter = true
// Music = Goated