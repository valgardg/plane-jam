using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource planeCrashSound;

    void OnEnable()
    {
        PlaneController.OnPlaneCrashed += PlayPlaneCrashSound;
    }
    
    void OnDisable()
    {
        PlaneController.OnPlaneCrashed -= PlayPlaneCrashSound;
    }

    private void PlayPlaneCrashSound()
    {
        if (planeCrashSound != null)
        {
            planeCrashSound.Play();
        }
    }
}
