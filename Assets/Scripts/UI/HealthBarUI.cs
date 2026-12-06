using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Health target;
    [SerializeField] private Image fillImage;

    private void Start()
    {
        target.OnHealthChanged += UpdateBar;
        UpdateBar(target.CurrentHealth, target.MaxHealth);
    }

    private void OnDestroy()
    {
        if (target != null) target.OnHealthChanged -= UpdateBar;
    }

    private void UpdateBar(int current, int max)
    {
        fillImage.fillAmount = (float)current / max;
    }
}