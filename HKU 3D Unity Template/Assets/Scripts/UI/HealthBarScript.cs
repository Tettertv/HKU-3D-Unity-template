using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarScript : MonoBehaviour
{
    [SerializeField] private Slider healthBarSlider;
    [SerializeField] private TextMeshProUGUI healthBarValueText;

    public void DetectHit(int maxHealth, int curretHealth)
    {
        healthBarValueText.text = curretHealth.ToString() + "/" + maxHealth.ToString();

        healthBarSlider.value = curretHealth;
        healthBarSlider.maxValue = maxHealth;
    }
}
