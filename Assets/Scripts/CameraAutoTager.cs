using Unity.Cinemachine;
using UnityEngine;
using System.Collections;
public class CameraAutoTager : MonoBehaviour
{
    private CinemachineCamera vcam;

    void Awake()
    {
        vcam = GetComponent<CinemachineCamera>();
    }

    public void SetFollowPlayer(Transform target)
    {
        if(vcam == null)
        {
            vcam = GetComponent<CinemachineCamera>();
        }

        vcam.Follow = target;
        vcam.LookAt = target;
        Debug.Log("camera da follow player");
    }
}
