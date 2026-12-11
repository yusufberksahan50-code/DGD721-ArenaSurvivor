using UnityEngine;

// INCREASES health: the player walks into the potion and gets health back.
public class Potion : MonoBehaviour
{
    [SerializeField] private int healAmount = 25;

    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.Heal(healAmount);
            Destroy(gameObject); // a potion can be used only once
        }
    }
}
