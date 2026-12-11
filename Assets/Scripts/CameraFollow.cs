using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Transform pip;
    private Transform floor;

    private void LateUpdate()
    {
        if (pip == null)
        {
            var pipObj = GameObject.Find("Pip");
            if (pipObj != null) pip = pipObj.transform;
            if (pip == null) return;
        }

        if (floor == null)
        {
            var floorObj = GameObject.Find("Floor");
            if (floorObj != null) floor = floorObj.transform;
        }

        float x = pip.position.x + Tuning.CameraLookAhead;
        transform.position = new Vector3(x, 1.5f, -10f);

        if (floor != null)
        {
            floor.position = new Vector3(x, floor.position.y, floor.position.z);
        }
    }
}
