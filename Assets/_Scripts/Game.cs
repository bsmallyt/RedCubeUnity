using UnityEngine;
using UnityEngine.SceneManagement;

public enum MovementType
{
    None,
    Rotate,
    Paper,
    POV
}

public class Game : MonoBehaviour
{
    private MovementType movementMode;

    [Header("Inscribed")]
    public int level = 0;
    public GameObject player;
    public float levelTwoUnlock = 10f;
    public float levelThreeUnlock = 1000f;

    void Start()
    {
        ConfigureLevel();
    }

    void Update()
    {
        CheckHeightForLevel();
    }

    void ConfigureLevel()
    {
        switch (level)
        {
            case 1:
                movementMode = MovementType.Rotate;
                FollowCam.SET_POI(player);
                break;
            case 2:
                movementMode = MovementType.Paper;
                FollowCam.SET_POI(player);
                break;
            case 3:
                movementMode = MovementType.POV;
                break;
            default:
                movementMode = MovementType.Rotate;
                FollowCam.SET_POI(player);
                break;
        }

        RedCube redcube = player.GetComponent<RedCube>();
        if (redcube != null) redcube.SetMovementMove(movementMode);
    }

    void CheckHeightForLevel()
    {
        float y = player.transform.position.y;

        if (y <= levelTwoUnlock && movementMode != MovementType.Rotate)
        {
            level = 1;
            ConfigureLevel();
        }
        else if (y >= levelTwoUnlock && movementMode != MovementType.Paper)
        {
            level = 2;
            ConfigureLevel();
        } 
        else if (y >= levelThreeUnlock && movementMode != MovementType.POV)
        {
            level = 3;
            ConfigureLevel();
        }
    }
}
