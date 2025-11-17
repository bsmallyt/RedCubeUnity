using UnityEngine;

public class CamLight : MonoBehaviour
{
    public Transform camTrans;
    public Transform cubeTrans;

    void LateUpdate()
    {
        if (!camTrans || !cubeTrans) return;

        Vector3 pos = transform.position;

        pos.y = cubeTrans.position.y;

        pos.x = camTrans.position.x;
        pos.z = camTrans.position.z;

        transform.position = pos;

        transform.rotation = camTrans.rotation;
    }
}
