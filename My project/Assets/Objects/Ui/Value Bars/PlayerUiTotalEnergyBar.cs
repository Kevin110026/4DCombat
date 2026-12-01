using UnityEngine;
using UnityEngine.UI;

public class PlayerUiTotalEnergyBar : MonoBehaviour
{
    public CharacterScript characterScript;
    private Slider slider;
    void Awake()
    {
        slider = gameObject.GetComponent<Slider>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (characterScript != null)
        {
            slider.value = characterScript.stateScript.TotalEnergy / characterScript.stateScript.TotalEnergyMax;
        }
    }
}
