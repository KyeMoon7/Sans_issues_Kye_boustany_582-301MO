using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Commencer : MonoBehaviour
{
    public string nomDeLaScene = "Niveau1"; // Nom exact ☝️
    public AudioSource transition;

    public void ChangeLaScene()
    {
        transition.Play();
        StartCoroutine(LoadAfterSound());
    }
     IEnumerator LoadAfterSound()
    {
        yield return new WaitForSeconds(transition.clip.length);
        SceneManager.LoadScene(nomDeLaScene);
    }
}