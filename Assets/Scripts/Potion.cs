// CHILD CLASS of Interactable: INCREASES health.
public class Potion : Interactable
{
    protected override void Apply(Player player)
    {
        player.Heal(amount);   // amount comes from the base class (protected)
        base.Apply(player);    // also do the parent's behaviour: disappear
    }
}
