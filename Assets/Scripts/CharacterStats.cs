// DATA CLASS: a normal C# class, NOT a MonoBehaviour.
// It only holds the player's start data. The Player creates it with "new".
public class CharacterStats
{
    // private fields: nobody outside can change them
    private string name;
    private float speed;
    private int maxHealth;

    // properties (get only): others can read the values, but not change them
    public string Name
    {
        get { return name; }
    }

    public float Speed
    {
        get { return speed; }
    }

    public int MaxHealth
    {
        get { return maxHealth; }
    }

    // constructor with parameters: runs when we write new CharacterStats(...)
    public CharacterStats(string name, float speed, int maxHealth)
    {
        this.name = name;
        this.speed = speed;
        this.maxHealth = maxHealth;
    }
}
