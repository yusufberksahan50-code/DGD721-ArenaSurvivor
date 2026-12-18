using UnityEngine;

// CHILD CLASS of Interactable: DECREASES health.
// It follows the player and hurts them on touch.
public class Enemy : Interactable
{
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

    // no base.Apply() here: the enemy must NOT disappear
    protected override void Apply(Player player)
    {
        player.TakeDamage(amount);
        transform.position = startPosition; // go back, so it does not hit again at once
    }
}
