using System;
using UnityEngine;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private GameObject specialShopUI;
    [SerializeField] private GameObject optionsUI;
    [SerializeField] private AudioSource audioSource;


    public void PlayMenuSound()
    {
        audioSource.PlayOneShot(audioSource.clip);
    }
    public void OnMaterialButtonClicked()
    {
        resourceManager.AddMaterial(resourceManager.materialsPerClick);
        
    }

    public void OnSpecialShopOpen()
    {
        specialShopUI.gameObject.SetActive(true);
        PlayMenuSound();

    }

    public void OnSpecialShopClose()
    {
        specialShopUI.gameObject.SetActive(false);
        PlayMenuSound();

    }

    public void OnOptionsOpen()
    {
        optionsUI.gameObject.SetActive(true);
        PlayMenuSound();
    }
    public void OnOptionsCLose()
    {
        optionsUI.gameObject.SetActive(false);
        PlayMenuSound();
    }
}
