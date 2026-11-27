using UnityEngine;

public sealed class UtilityManager : MonoBehaviour
{
    public AudioManager Audio { get; private set; }
    public SaveManager Save { get; private set; }

    private void Awake()
    {
        Audio = GetComponentInChildren<AudioManager>(true);
        Save = GetComponentInChildren<SaveManager>(true);
    }
}
