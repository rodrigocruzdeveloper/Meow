using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private float speed;
    [SerializeField] private float wakeUpDistance;

    private Animator animator;

    private bool wakeUp;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }


    private void Start()
    {
        wakeUp = false;
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {
        if (Vector2.Distance(transform.position, player.transform.position) < wakeUpDistance)
        {
            wakeUp = true;
            animator.SetBool("pWakeUp", wakeUp);
        }

        if(wakeUp)
        {
            Vector2 p = new Vector2(player.transform.position.x, transform.position.y);
            transform.position = Vector2.Lerp(transform.position, p, speed * Time.deltaTime);
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "PlayerAttack")
        {
            Destroy(gameObject);
        }        
    }
}
