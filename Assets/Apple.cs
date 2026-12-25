using UnityEngine;

public class Apple : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("sabad"))
        {
            FindObjectOfType<ScoreManager>().AddScore();
            Destroy(gameObject);
        }
    }
}