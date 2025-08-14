using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour{
    public void PlayGame(){
        // Mengganti scene ke SampleScene
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame(){
        // Mengeluarkan aplikasi
        Application.Quit();
    }
}
