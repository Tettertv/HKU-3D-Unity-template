using System;
using UnityEngine;

public class HittableComponent : MonoBehaviour
{
    [SerializeField] private AudioEventSO hitAudio1;
    [SerializeField] private GameObject hitVFX1;
    [SerializeField] private Transform hitVFX1Location;
    [SerializeField] private int VFX1SpawnAmount;

    [SerializeField] private bool usesEvent;
    public event Action<int> OnHit;

    private int amountOfVFXSpawned;

    private void Awake()
    {
        if(hitVFX1Location != null)
        {
            return;
        }
        hitVFX1Location = gameObject.transform;
    }

    public void GetHit(PlayerAttackData incomingData)
    {
        Debug.Log("I just got hit!" + incomingData.baseDamage);

        AudioManagerScript.Instance.PlayOneShot(hitAudio1, transform.position); //Likely dont want this here

        GetComponent<WobbleTest>()?.Hit(); //Likely Dont want this here
        HandleVFX();
        if (!usesEvent)
        {
            return;
        }
        OnHit.Invoke(incomingData.baseDamage);
    }

    private void HandleVFX()
    {
        if (amountOfVFXSpawned >= VFX1SpawnAmount)
        {
            Debug.Log("No more VFX for u"); 
            return;
        }

        Instantiate(hitVFX1, hitVFX1Location);
        amountOfVFXSpawned++;
    }
}
