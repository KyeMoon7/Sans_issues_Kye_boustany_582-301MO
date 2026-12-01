using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public string nomDeLaScene2 = "Menu"; // Nom exact ☝️
   

    public void RetourMenu()
    {
       SceneManager.LoadScene(nomDeLaScene2);
    }
     
}