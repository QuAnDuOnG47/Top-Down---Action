using UnityEngine;
using Unity.Cinemachine;
using UnityEditor.SearchService;

public class SpawnPoints : MonoBehaviour
{
    [SerializeField] private string transitionName;


    void Start()
    {
        if(transitionName == SecmentManager.Instance.sceneTransitionName)
        {
            PlayerControll.Instance.transform.position = this.transform.position;
            CameraAutoTager cameraAuto = FindObjectOfType<CameraAutoTager>();
            if(cameraAuto != null)
            {
                cameraAuto.SetFollowPlayer(PlayerControll.Instance.transform);
            }
            else
            {
                Debug.Log("Khong thay player");
            }
            // FadeController.Instance.FadeIn();
        }
    }
}
