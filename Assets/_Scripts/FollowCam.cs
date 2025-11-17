using UnityEngine;

public class FollowCam : MonoBehaviour
{
    static private FollowCam S;
    static public GameObject POI;

    public enum eView { front, side, POV };

    [Header("Inscribed")]
    public float easing = 0.05f;
    public float rotateSpeed = 3f;
    public float cubeDistance = 10f;
    public float yFollow = 0.05f;
    public float vertOffset = 1.5f;
    public float povOffset = 0.5f;

    [Header("Dynamic")]
    public eView currentView = eView.front;

    void Awake()
    {
        S = this;
    }

    void LateUpdate()
    {
        if (POI == null) return;

        RedCube redcube = POI.GetComponent<RedCube>();
        if (redcube != null)
            EnforceViewRestrictions(redcube);

        Vector3 offset = GetOffsetForView(currentView);
        Vector3 targetPos = POI.transform.position + offset;

        ApplyViewConstraints(currentView, POI.transform.position, ref targetPos);

        Vector3 smoothedPos = Vector3.Lerp(transform.position, targetPos, easing);
        smoothedPos.y = Mathf.Lerp(transform.position.y, targetPos.y, yFollow);
        transform.position = smoothedPos;
    }

    void ApplyViewConstraints(eView view, Vector3 poiPos, ref Vector3 targetPos)
    {
        switch (view)
        {
            case eView.front:
                targetPos.z = poiPos.z - cubeDistance;
                transform.rotation = Quaternion.Euler(0, 0, 0);
                break;
            case eView.side:
                targetPos.x = poiPos.x - cubeDistance;
                transform.rotation = Quaternion.Euler(0, 90, 0);
                break;
            case eView.POV:
                targetPos = POI.transform.position + POI.transform.forward * povOffset;
                transform.rotation = POI.transform.rotation;
                break;
            default:
                targetPos.z = poiPos.z - cubeDistance;
                transform.rotation = Quaternion.Euler(0, 0, 0);
                break;
        }
    }   

    Vector3 GetOffsetForView(eView view)
    {
        switch (view)
        {
            case eView.front:
                return new Vector3(0, vertOffset, -cubeDistance);
            case eView.side:
                return new Vector3(-cubeDistance, vertOffset, 0);
            default:
                return new Vector3(0, vertOffset, -cubeDistance);
        }
    }

    public static void SET_POI(GameObject go) => POI = go;

    public static void SWITCH_VIEW(eView? newView = null)
    {
        if (S == null) return;
        if (newView == null) {
            S.currentView = S.GetNextView(S.currentView);
        } else {
            S.currentView = newView.Value;
        }
    }

    eView GetNextView(eView current)
    {
        switch (current)
        {
            case eView.front:
                return eView.side;
            case eView.side:
                return eView.front;
            default:
                return eView.front;
        }
    }
    
    public static eView CURRENT_VIEW => S.currentView;

    void EnforceViewRestrictions(RedCube redcube)
    {
        MovementType mode = redcube.CurrentMovementMode;
        FollowCam.eView desiredView = currentView;

        switch (mode)
        {
            case MovementType.Rotate:
                desiredView = eView.front;
                break;
            case MovementType.Paper:
                if (currentView == eView.POV)
                    desiredView = eView.front;
                break;
            case MovementType.POV:
                desiredView = eView.POV;
                break;
        }

        // Only update if view actually changed
        if (currentView != desiredView)
        {
            currentView = desiredView;
            redcube.UpdateConstraintsForView(currentView); // <-- sync Rigidbody
        }
    }
}
