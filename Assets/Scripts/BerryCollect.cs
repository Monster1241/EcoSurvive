using UnityEngine;

public class BerryCollect : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Berry Collected!");
            Destroy(gameObject);
            // Later: increase player hunger/food
        }
    }
}