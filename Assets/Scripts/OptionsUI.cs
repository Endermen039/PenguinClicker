using UnityEngine;
using UnityEngine.UI;

public class OptionsUI : MonoBehaviour
{
    [SerializeField] private OptionsManager optionsManager;
    [SerializeField] private Slider masterVolumeSlider;

    private void Start()
    {
        masterVolumeSlider.SetValueWithoutNotify(
            optionsManager.GetMasterVolume()
        );
    }
}
