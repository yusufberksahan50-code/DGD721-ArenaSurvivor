using UnityEngine;

// BASE CLASS: everything that does something to the Player when they touch.
// The touch code is written only ONCE, here. Children only say WHAT happens.
public class Interactable : MonoBehaviour
{
    // protected: the child classes can use it, other classes cannot
    [SerializeField] protected int amount = 20;

    // Unity calls this when another collider enters our trigger collider
    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            Apply(player); // runs the child's version (override)
        }
    }

    // virtual: a child class can change (override) this method
    // default behaviour: the object is used once and disappears
    protected virtual void Apply(Player player)
    {
        Destroy(gameObject);
    }
}
