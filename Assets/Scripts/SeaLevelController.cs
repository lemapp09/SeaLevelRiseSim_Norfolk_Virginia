using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SeaLevelController : MonoBehaviour
{
    [SerializeField] private Transform waterTransform;
    [SerializeField] private Slider yearSlider;
    [SerializeField] private TextMeshProUGUI yearText;
    
    // Sea level rise parameters
    private float baseWaterY = 0.19f;      // Where water starts (below ground)
    private float maxRiseMeters = 0.02f;    // Max water rise (1.5 meters for demo)
    
    private int startYear = 2050;
    private int endYear = 2100;
    
    private void Start()
    {
        // Initialize slider
        yearSlider.minValue = 0;
        yearSlider.maxValue = 1;
        yearSlider.value = 0;
        
        // Hook slider to update function
        yearSlider.onValueChanged.AddListener(OnSliderValueChanged);
        
        // Set initial water position
        UpdateWaterLevel(0);
    }
    
    private void OnSliderValueChanged(float sliderValue)
    {
        UpdateWaterLevel(sliderValue);
    }
    
    private void UpdateWaterLevel(float normalizedValue)
    {
        // Calculate water height based on slider (0 to 1)
        float waterRise = normalizedValue * maxRiseMeters;
        float newWaterY = baseWaterY + waterRise;
        
        // Move water plane
        waterTransform.position = new Vector3(
            waterTransform.position.x,
            newWaterY,
            waterTransform.position.z
        );
        
        // Calculate and display year
        int currentYear = Mathf.RoundToInt(
            Mathf.Lerp(startYear, endYear, normalizedValue)
        );
        
        // Update UI text
        yearText.text = $"Year: {currentYear} | Water Rise: {(waterRise * 225.0f):F2}m";
    }
}
