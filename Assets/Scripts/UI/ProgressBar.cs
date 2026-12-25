using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple progress bar component for UI
/// </summary>
public class ProgressBar : MonoBehaviour
{
    public Image fillImage;
    
    [Range(0f, 1f)]
    public float currentValue = 0f;
    
    private void Update()
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = currentValue;
        }
    }
    
    public float value
    {
        get { return currentValue; }
        set { SetValue(value); }
    }

    public void SetValue(float value)
    {
        currentValue = Mathf.Clamp01(value);
    }
    
    public float GetValue()
    {
        return currentValue;
    }
}
