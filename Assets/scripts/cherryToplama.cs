using UnityEngine;

public class cherryToplama: MonoBehaviour
{
    private void OnTriggerEnter2D (Collider2D temas)
    {
        if(temas.gameObject.tag == "Player")
        {
            cherryText.cherryScore_int += 1;
            Destroy(this.gameObject);
        }
    }
}
