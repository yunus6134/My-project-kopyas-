using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float hareket;
    public int hareketHiz;
    public int ziplama;
    public bool karakterYerde = false;
    public bool faceright = true;

    Rigidbody2D rb;

    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
      hareket = Input.GetAxis("Horizontal");
      rb.linearVelocity = new Vector2(hareket * hareketHiz * 10, rb.linearVelocityY);
      if (Input.GetKeyDown(KeyCode.Space) && karakterYerde == true)
      {
        anim.SetBool("jump", true);
        rb.linearVelocity = Vector2.up *ziplama * 10;
        karakterYerde = false;
      }
      if(hareket>0 && faceright == false)
      {
        turn();
      }
      if(hareket<0 && faceright == true)
      {
        turn();
      }
      anim.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x));
  
    }
       private void OnCollisionEnter2D(Collision2D temas)
       {
        if(temas.gameObject.tag == "zemin")
        {
          karakterYerde = true;
          anim.SetBool("jump", false);
        }
       } 
       void turn()
       {
        faceright = !faceright;
        Vector2 yenihareket = transform.localScale;
        yenihareket.x *= -1;
        transform.localScale = yenihareket;
       }
}