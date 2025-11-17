using UnityEngine;

public class SliceVisibility : MonoBehaviour
{
    public GameObject cube;
    public float sliceThickness = 0.5f;

    void LateUpdate()
    {
        if (cube == null) return;

        FollowCam.eView currentView = FollowCam.CURRENT_VIEW;
        if (FollowCam.CURRENT_VIEW == FollowCam.eView.POV) return;

        Vector3 cubePos = cube.transform.position;

        foreach (Renderer rend in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (rend.gameObject == cube) continue;

            Bounds b = rend.bounds;
            bool inSlice = false;

            switch (currentView)
            {
                case FollowCam.eView.front:
                    float cubeMinZ = cubePos.z - sliceThickness / 2f;
                    float cubeMaxZ = cubePos.z + sliceThickness / 2f;
                    inSlice = b.max.z >= cubeMinZ && b.min.z <= cubeMaxZ;
                    break;

                case FollowCam.eView.side:
                    float cubeMinX = cubePos.x - sliceThickness / 2f;
                    float cubeMaxX = cubePos.x + sliceThickness / 2f;
                    inSlice = b.max.x >= cubeMinX && b.min.x <= cubeMaxX;
                    break;
            }

            rend.enabled = inSlice;
        }
    }
}
