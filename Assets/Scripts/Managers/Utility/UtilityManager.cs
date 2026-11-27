using UnityEngine;

public sealed class UtilityManager : MonoBehaviour
{
    public SaveManager Save { get; private set; }

    private void Awake()
    {
        Save = GetComponentInChildren<SaveManager>(true);
    }
}
