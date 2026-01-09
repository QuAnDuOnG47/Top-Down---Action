using UnityEngine;

public class SecmentManager : MonoBehaviour
{   
    public static SecmentManager Instance { get; private set; }
    public string sceneTransitionName { get; private set; }

    public void SetTransitionName(string name)
    {
        sceneTransitionName = name;
    }
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            if(this.transform.parent != null)
            {
                this.transform.parent = null;
                Debug.Log("SecmentManager was parented! Unparenting to maintain persistence");
            }
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
}
