using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    private int healingValue = 20;
    private int damagingValue = 25;

    [SerializeField] private PlayerHealth ph;

    [SerializeField] private Button BTN_Heal;
    [SerializeField] private Button BTN_Damage;
    [SerializeField] private Button BTN_Kill;
    [SerializeField] private Button BTN_Revive;

    [SerializeField] private Slider HealthBar;

    void OnEnable()
    {
        BTN_Heal.onClick.AddListener(EmulateHealing);
        BTN_Damage.onClick.AddListener(EmulateDamaging);
        BTN_Kill.onClick.AddListener(EmulateKilling);
        BTN_Revive.onClick.AddListener(EmulateReviving);

        ph.onPlayerHurt.AddListener(CheckHurt);
        ph.onPlayerHealed.AddListener(CheckHealed);
    }

    private void OnDisable()
    {
        BTN_Heal.onClick.RemoveListener(EmulateHealing);
        BTN_Damage.onClick.RemoveListener(EmulateDamaging);
        BTN_Kill.onClick.RemoveListener(EmulateKilling);
        BTN_Revive.onClick.RemoveListener(EmulateReviving);

        ph.onPlayerHurt.RemoveListener(CheckHurt);
        ph.onPlayerHealed.RemoveListener(CheckHealed);
    }

    private void Start()
    {
        BTN_Heal.interactable = false;
        BTN_Revive.interactable = false;
        HealthBar.value = 100;
    }
    // Functions that call the PlayerHealth class.
    // Also calls to the Visual Update
    void EmulateHealing()
    {
        ph.Healing(healingValue);
    }
    void EmulateDamaging()
    {
        ph.Damaging(damagingValue);
    }
    void EmulateKilling()
    {
        ph.Kill();
    }
    void EmulateReviving()
    {
        ph.Revive();
    }


    // If life goes under 0, I deactivate Healing, Damaging and Kill buttons. And activate Revive.
    // Otherwise, I just activate healing.
    void CheckHurt()
    {
        UpdateHealthBar();

        if (ph.Health <= 0)
        {
            BTN_Heal.interactable = false;
            BTN_Kill.interactable = false;
            BTN_Damage.interactable = false;
            BTN_Revive.interactable = true;
        }
        else
        {
            BTN_Heal.interactable = true;
        }
    }
    // If life goes at maximum, I deactivate Revive and Healing, but activate Kill and Damage.
    void CheckHealed()
    {
        UpdateHealthBar();

        if (ph.Health == ph.MaxHealth)
        {
            BTN_Heal.interactable = false;
            BTN_Kill.interactable = true;
            BTN_Damage.interactable = true;
            BTN_Revive.interactable = false;
            
        }
    }

    // Updates the reference to the player health visually.
    void UpdateHealthBar()
    {
        HealthBar.value = (float)ph.Health / ph.MaxHealth;
    }

}
