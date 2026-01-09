using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [System.Obsolete]
    private CinemachineCamera virtualCamera;

    public static object Instance { get; internal set; }

    [System.Obsolete]
    public void SetPlayerCameraFollow()
    {
        virtualCamera = FindAnyObjectByType<CinemachineCamera>();
        virtualCamera.Follow = PlayerControll.Instance.transform;
    }
}
