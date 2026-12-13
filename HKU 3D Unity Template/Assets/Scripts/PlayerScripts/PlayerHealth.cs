using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float maxHealth;

    public float currentHealth;

    [Header("References")]
    [SerializeField] private AudioEventSO hitSound1;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void GetHit(float damageAmount)
    {
        AudioManagerScript.Instance.PlayOneShot(hitSound1, transform.position); //Likely dont want this here
        currentHealth -= damageAmount;

        Debug.Log("current health is now " + currentHealth);
    }

}
