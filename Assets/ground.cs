using UnityEngine;

public class ground : MonoBehaviour
{
    public GameObject losePanel;
    public AppleSpawner appleSpawner;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Apple"))
        {
            if (losePanel != null)
                losePanel.SetActive(true);

            if (appleSpawner != null)
                appleSpawner.StopSpawning();

            Time.timeScale = 0f;
        }
    }
}
