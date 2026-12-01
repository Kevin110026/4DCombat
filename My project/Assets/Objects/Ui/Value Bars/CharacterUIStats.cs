using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class CharacterUIStats : MonoBehaviour
{
    [SerializeField, FormerlySerializedAs("characterScript")]
    private CharacterScript _characterScript;

    // Edited: keep all child bars bound to the current character.
    public CharacterScript characterScript
    {
        get => _characterScript;
        set
        {
            _characterScript = value;
            if (Hp != null) Hp.characterScript = value;
            if (TotalEnergy != null) TotalEnergy.characterScript = value;
            if (BurstEnergy != null) BurstEnergy.characterScript = value;
            if (value != null)
            {
                transform.localPosition = pos;
            }
            else
            {
                transform.localPosition = pos + transform.right * 100000;
            }
        }
    }

    public PlayerUiHpBar Hp;
    public PlayerUiTotalEnergyBar TotalEnergy;
    public PlayerUiBurstEnergyBar BurstEnergy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Vector3 pos;

    void Awake()
    {
        pos = transform.localPosition;
        characterScript = _characterScript;
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
    }
}
