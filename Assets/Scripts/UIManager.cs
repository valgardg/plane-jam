using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject crashScreen;

    void OnEnable()
    {
        PlaneController.OnPlaneCrashed += ShowCrashScreen;
    }
    
    void OnDisable()
    {
        PlaneController.OnPlaneCrashed -= ShowCrashScreen;
    }

    private void ShowCrashScreen()
    {
        crashScreen.SetActive(true);
    }
}
