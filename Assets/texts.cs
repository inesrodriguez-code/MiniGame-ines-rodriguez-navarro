using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class texts : MonoBehaviour
{
    public Rigidbody player;
    Animator animator;
    private float timer;
    private bool hasWon = true;
    public TMPro.TextMeshProUGUI won;
    public TMPro.TextMeshProUGUI gameover;
    public TMPro.TextMeshProUGUI rules;

    private void Timer()
    {
        timer = timer + Time.deltaTime;
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnCollisionEnter(Collision collider)
    {
        animator.SetTrigger("Lost");
        hasWon = false;
        Destroy(rules);
        gameover.alpha = 1f;
    }

    private void Win()
    {
        if (timer >= 30 && hasWon == true)
        {
            animator.SetTrigger("Won");
            Destroy(rules);
            won.alpha = 1f;
        }
    }

    private void Update()
    {
        Timer();
        Win();
    }

}
