using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private int maxHealth;
[SerializeField] private int currentHealth;

    [Header("References")]
    [SerializeField] private AudioEventSO hitSound1;

    public event EventHandler HealthOnHit;

    private void Start()
    {
        currentHealth = maxHealth;
        healthBarScript.DetectHit(maxHealth, currentHealth);
    }

    public void GetHit(int damageAmount)
    {
        currentHealth -= damageAmount;
        HandleHit();
    }


    [SerializeField] private HealthBarScript healthBarScript;

    private void HandleHit()
    {
        AudioManagerScript.Instance.PlayOneShot(hitSound1, transform.position); //Likely dont want this here

        healthBarScript.DetectHit(maxHealth, currentHealth);
    }
}
