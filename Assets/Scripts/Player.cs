using UnityEngine;

// MAIN CHARACTER: the cube the player moves with WASD or the arrow keys.
public class Player : MonoBehaviour
{
    // values we set in the Inspector (private, but visible in Unity)
    [SerializeField] private string playerName = "Hero";
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int maxHealth = 100;

    private CharacterStats stats;   // object of our data class
    private int health;             // the real value behind the Health property

    // PROTECTED VALUE: the setter has a guard.
    // Health can never be below 0 and never above MaxHealth.
    public int Health
    {
        get { return health; }
        private set
        {
            if (value < 0)
            {
                health = 0;
            }
            else if (value > stats.MaxHealth)
            {
                health = stats.MaxHealth;
            }
            else
            {
                health = value;
            }
        }
    }

    // calculated property (get only): it is not stored, it is calculated from health
    public bool IsAlive
    {
        get { return health > 0; }
    }

    // a MonoBehaviour has no constructor, so start values are set here
    void Start()
    {
        stats = new CharacterStats(playerName, moveSpeed, maxHealth);
        Health = stats.MaxHealth;
    }

    void Update()
    {
        if (!IsAlive)
        {
            return; // dead players cannot move
        }

        float x = Input.GetAxis("Horizontal"); // A/D or Left/Right
        float z = Input.GetAxis("Vertical");   // W/S or Up/Down
        Vector3 direction = new Vector3(x, 0f, z);
        transform.Translate(direction * stats.Speed * Time.deltaTime);
    }

    // the Enemy calls this
    public void TakeDamage(int amount)
    {
        Health = Health - amount; // the guard in the setter stops it at 0
    }

    // the Potion calls this
    public void Heal(int amount)
    {
        Health = Health + amount; // the guard in the setter stops it at MaxHealth
    }

    // simple text on the screen
    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(10, 10, 500, 40), stats.Name + "   Health: " + Health + " / " + stats.MaxHealth);

        if (!IsAlive)
        {
            GUI.Label(new Rect(10, 50, 500, 40), "GAME OVER");
        }
    }
}
