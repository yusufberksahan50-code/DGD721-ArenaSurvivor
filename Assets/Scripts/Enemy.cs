using UnityEngine;

// DECREASES health: the enemy follows the player and hurts them on touch.
public class Enemy : MonoBehaviour
{
    [SerializeField] private int damage = 20;
    [SerializeField] private float speed = 2f;
    [SerializeField] private Player target;   // drag the Player here in the Inspector

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (target == null || !target.IsAlive)
        {
            return; // no player or player is dead: stop chasing
        }

        transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
    }

    // Unity calls this when another collider enters our trigger collider
    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.TakeDamage(damage);
            transform.position = startPosition; // go back, so it does not hit again at once
        }
    }
}
