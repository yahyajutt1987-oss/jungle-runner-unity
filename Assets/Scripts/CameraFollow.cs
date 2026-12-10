using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Transform pip;

    private void LateUpdate()
    {
        if (pip == null)
        {
            var pipObj = GameObject.Find("Pip");
            if (pipObj != null) pip = pipObj.transform;
            if (pip == null) return;
        }

        float x = Mathf.Clamp(pip.position.x, Tuning.CameraMinX, Tuning.CameraMaxX);
        transform.position = new Vector3(x, 1.5f, -10f);
    }
}
