using UnityEngine;

public class AutoClicker : MonoBehaviour
{
    float timer;
    public GameManager gameManager;
    public Animator animator ;
    
    void Update()
    {
        gameObject.transform.Rotate(0, 0, Time.deltaTime * 10);
        timer += Time.deltaTime;
        if(timer >= 1)
        {
            timer = 0;
            gameManager.AddScore(0.4f);
            animator.Play("CursorClip", 0, 0);
        }
    }
    public void Init(GameManager _gameManager)
    {
        gameManager = _gameManager;
    }
}
