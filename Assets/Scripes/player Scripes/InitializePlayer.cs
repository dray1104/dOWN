using UnityEngine;

public class InitializePlayer : MonoBehaviour
{
   public Transform cam;
   public Animator anim;
    void Start()
    {
        Player.PlayerCam = cam;
        Player.PlayerAnim = anim;
    }

}
