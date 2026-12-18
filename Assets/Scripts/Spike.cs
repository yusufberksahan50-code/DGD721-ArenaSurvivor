// CHILD CLASS of Interactable: a trap on the ground that DECREASES health.
// It does not move and it stays in the scene after it hurts the player.
public class Spike : Interactable
{
    protected override void Apply(Player player)
    {
        player.TakeDamage(amount); // no base.Apply(): the spike stays
    }
}
