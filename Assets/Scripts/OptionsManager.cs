using UnityEngine;

public class OptionsManager : MonoBehaviour
{
    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;

        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
        Debug.Log(volume);
    }

    public float GetMasterVolume()
    {
        return PlayerPrefs.GetFloat("MasterVolume", 1f);
    }

    private void Awake()
    {
        AudioListener.volume = GetMasterVolume();
    }
}
