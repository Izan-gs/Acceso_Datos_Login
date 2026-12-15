using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements.Experimental;
using UnityEngine.Video;

public class PlayerHealth : MonoBehaviour
{
    // Variables
    private int health;
    [SerializeField] private int maxHealth = 100;

    // Events
    public UnityEvent onPlayerHurt = new UnityEvent();
    public UnityEvent onPlayerHealed = new UnityEvent();

    // Getters && Setters
    public int Health
    {
        get { return health; }
        private set { health = Mathf.Clamp(value, 0, maxHealth); }
    }
    public int MaxHealth
    {
        get { return maxHealth; }
    }
    // Start is called before the first frame update
    void Start()
    {
        Health = maxHealth;
    }
    // Damages the player and invokes damaged event
    public void Damaging(int damageRecived)
    {
        Health -= damageRecived;
        onPlayerHurt.Invoke();
    }
    // Heals the player and invokes healed event
    public void Healing(int healingRecived)
    {
        Health += healingRecived;
        onPlayerHealed.Invoke();
    }
    // Returns true if is dead and false if not
    public bool IsDead()
    {
        return health <= 0;
    }
    // Kills the player and invokes damaged event
    public void Kill()
    {
        if (!IsDead())
        {
            Health = 0;
            onPlayerHurt.Invoke();
        }
    }
    // Revives the player and invokes the healed event
    public void Revive()
    {
        if (IsDead())
        {
            Health = maxHealth;
            onPlayerHealed.Invoke();
        }
    }
}
