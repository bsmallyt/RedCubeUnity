using UnityEngine;
using UnityEngine.SceneManagement;

public class Game : MonoBehaviour
{

    [Header("Inscribed")]
    public GameObject player;

    void Start()
    {
        FollowCam.SET_POI(player);
    }
}
