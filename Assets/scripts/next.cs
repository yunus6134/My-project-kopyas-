using UnityEngine;

public class button : MonoBehaviour
{
  
    public GameObject panel;
    public GameObject karakter;

    private void OnCollisionEnter2D(Collision2D temas)
    {

        if(temas.gameObject.tag == "Player")
        {
            panel.SetActive(true);
            karakter.SetActive(false);
        }
    }
}
