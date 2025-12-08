using UnityEngine;

public class CamLight : MonoBehaviour
{
    public Transform camTrans;      // camera to follow
    public Transform cubeTrans;     // cube for vertical reference

    [Header("Smoothing")]
    public float moveSpeed = 5f;    // horizontal & forward smoothing
    public float yFollow = 0.2f;    // vertical smoothing
    public float rotateSpeed = 2f;  // rotation smoothing

    void LateUpdate()
    {
        if (!camTrans || !cubeTrans) return;

        // Target position based on camera and cube
        Vector3 targetPos = new Vector3(
            camTrans.position.x,
            cubeTrans.position.y,   // follow cube's Y
            camTrans.position.z
        );

        // Smoothly interpolate horizontal (X/Z)
        Vector3 newPos = new Vector3(
            Mathf.Lerp(transform.position.x, targetPos.x, moveSpeed * Time.deltaTime),
            0,
            Mathf.Lerp(transform.position.z, targetPos.z, moveSpeed * Time.deltaTime)
        );

        // Smooth vertical movement (Y)
        float smoothY = Mathf.Lerp(transform.position.y, targetPos.y, yFollow);

        transform.position = new Vector3(newPos.x, smoothY, newPos.z);

        // Smoothly interpolate rotation to match camera
        transform.rotation = Quaternion.Slerp(transform.rotation, camTrans.rotation, rotateSpeed * Time.deltaTime);
    }
}
