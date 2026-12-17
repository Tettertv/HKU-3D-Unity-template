using UnityEngine;

public class TempDistanceCheck : MonoBehaviour
{
    private bool hasTriggered;
    [SerializeField] private SkeletonEnemyMainScript mainScript;
    private void Start()
    {
        hasTriggered = false;
    }
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            hasTriggered = true;
            mainScript.PlayerIndistance(collider.transform);
            gameObject.SetActive(false);
        }
    }
}
