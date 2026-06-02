using UnityEngine;
using UnityEngine.UI;

public class cherryText : MonoBehaviour
{
public Text cherryScore;
public static int cherryScore_int =0;

  private void Update()
  { 
    cherryScore.text =cherryScore_int.ToString();
  }
}
