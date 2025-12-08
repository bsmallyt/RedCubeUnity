using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{
    private Collider goalCollider;

    void Awake()
    {
        goalCollider = GetComponent<Collider>();
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Bounds playerBounds = other.bounds;
        Bounds goalBounds = goalCollider.bounds;

        if (goalBounds.Contains(playerBounds.min) && goalBounds.Contains(playerBounds.max))
        {
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            int nextIndex = currentIndex + 1;

            if (nextIndex >= SceneManager.sceneCountInBuildSettings)
                nextIndex = 0;

            SceneManager.LoadScene(nextIndex);
        }
    }
}