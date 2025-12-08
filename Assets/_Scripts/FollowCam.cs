using UnityEngine;

public class FollowCam : MonoBehaviour
{
    static private FollowCam S;
    static public GameObject POI;

    public enum eView { front, side }

    [Header("Inscribed")]
    public float moveSpeed = 2f;      // speed for smooth horizontal/forward transitions
    public float rotateSpeed = 2f;    // speed for smooth rotation transition
    public float yFollow = 0.2f;      // smooth vertical follow
    public float cubeDistance = 10f;
    public float vertOffset = 1.5f;

    [Header("Dynamic")]
    public eView currentView = eView.front;
    private eView previousView;

    void Awake()
    {
        S = this;
        previousView = currentView;
    }

    void LateUpdate()
    {
        if (POI == null) return;

        // Calculate target position and rotation based on current view
        Vector3 targetPos = Vector3.zero;
        Quaternion targetRot = Quaternion.identity;

        switch (currentView)
        {
            case eView.front:
                targetPos = POI.transform.position + new Vector3(0, vertOffset, -cubeDistance);
                targetRot = Quaternion.Euler(0, 0, 0);
                break;
            case eView.side:
                targetPos = POI.transform.position + new Vector3(-cubeDistance, vertOffset, 0);
                targetRot = Quaternion.Euler(0, 90, 0);
                break;
        }

        // Smoothly interpolate horizontal and forward movement
        Vector3 horizontalPos = new Vector3(
            Mathf.Lerp(transform.position.x, targetPos.x, moveSpeed * Time.deltaTime),
            0,
            Mathf.Lerp(transform.position.z, targetPos.z, moveSpeed * Time.deltaTime)
        );

        // Smoothly interpolate vertical position separately
        float smoothY = Mathf.Lerp(transform.position.y, targetPos.y, yFollow);
        transform.position = new Vector3(horizontalPos.x, smoothY, horizontalPos.z);

        // Smoothly interpolate rotation
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);

        previousView = currentView;
    }

    public static void SET_POI(GameObject go) => POI = go;

    public static void SWITCH_VIEW(eView? newView = null)
    {
        if (S == null) return;

        if (newView == null)
            S.currentView = S.GetNextView(S.currentView);
        else
            S.currentView = newView.Value;
    }

    eView GetNextView(eView current)
    {
        switch (current)
        {
            case eView.front: return eView.side;
            case eView.side: return eView.front;
            default: return eView.front;
        }
    }

    public static eView CURRENT_VIEW => S.currentView;
}
