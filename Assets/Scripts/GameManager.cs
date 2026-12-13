using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    public void PlayChangeSound()
    {
        audioSource.PlayOneShot(audioSource.clip);
    }

    public void SceneTransition(int sceneNumber)
    {
        SceneManager.LoadScene(sceneNumber);
        PlayChangeSound();
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
        PlayChangeSound();
    }

    public void EndGame()
    {
        Application.Quit();
        
    }
}
