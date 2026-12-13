using UnityEngine;

public class EnemyColliderScript : MonoBehaviour
{
    [SerializeField] private float damage;

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            PlayerHealth health = collider.GetComponent<PlayerHealth>();
            health.GetHit(damage); //GetHit() funtion probs want to take more parameters;
        }
    }
}
