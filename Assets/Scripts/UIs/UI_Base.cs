using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class UI_Base : MonoBehaviour
{
    private readonly Dictionary<Type, UnityEngine.Object[]> objects = new();

    public bool IsInitialized { get; private set; }
    protected CanvasController Owner { get; private set; }

    public void Init(CanvasController owner)
    {
        if (IsInitialized)
        {
            return;
        }

        Owner = owner;
        OnInit();
        IsInitialized = true;
    }

    protected abstract void OnInit();

    public IEnumerator Show()
    {
        gameObject.SetActive(true);
        // OnShow에서 하위 패널들의 등장 연출을 조율하고 모두 끝날 때까지 기다린다.
        yield return OnShow();
    }

    public IEnumerator Hide()
    {
        // OnHide에서 하위 패널들의 퇴장 연출을 조율한 뒤 화면 전체를 끈다.
        yield return OnHide();
        gameObject.SetActive(false);
    }

    protected virtual IEnumerator OnShow()
    {
        yield break;
    }

    protected virtual IEnumerator OnHide()
    {
        yield break;
    }

    // Enum 멤버와 이름이 같은 자식 오브젝트를 찾아 정수 인덱스로 바인딩한다.
    protected void Bind<T>(Type enumType) where T : UnityEngine.Object
    {
        string[] names = Enum.GetNames(enumType);
        UnityEngine.Object[] boundObjects = new UnityEngine.Object[names.Length];

        for (int i = 0; i < names.Length; i++)
        {
            Transform child = FindChild(names[i]);
            boundObjects[i] = typeof(T) == typeof(GameObject)
                ? child.gameObject
                : child.GetComponent(typeof(T));
        }

        objects[typeof(T)] = boundObjects;
    }

    protected T GetUI<T>(int index) where T : UnityEngine.Object
    {
        return (T)objects[typeof(T)][index];
    }

    public Text GetText(int index) => GetUI<Text>(index);
    public Button GetButton(int index) => GetUI<Button>(index);
    public Image GetImage(int index) => GetUI<Image>(index);
    public GameObject GetGameObject(int index) => GetUI<GameObject>(index);
    public TextMeshProUGUI GetTextMeshPro(int index) => GetUI<TextMeshProUGUI>(index);

    private Transform FindChild(string childName)
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child.name == childName)
            {
                return child;
            }
        }

        return null;
    }
}
