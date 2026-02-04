using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class Cookie : MonoBehaviour
{
    public GameManager gameManager;
    public LayerMask cookieLayerMask;
    public Animator cookieAnimator;

    void Update()
    {
        bool clickedThisFrame = Mouse.current.leftButton.wasPressedThisFrame;
        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);
        if (clickedThisFrame == true)
        {
            RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, 100, cookieLayerMask);
            if (hit.collider != null)
            {
                cookieAnimator.Play("CookieClip", 0, 0);
                gameManager.AddScore(1);
            }
        }
       
        
    }
}
