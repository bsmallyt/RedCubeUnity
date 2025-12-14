using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{
    [Header("Scene to Load")]
    public string nextSceneName;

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
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                Debug.LogWarning("Goal: No nextSceneName assigned!");
            }
        }
    }
}
