using UnityEngine;
using UnityEngine.SceneManagement;

public class cube : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D temas)
     {
        if(temas.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(0);
            cherryText.cherryScore_int = 0;
        }
     }
}