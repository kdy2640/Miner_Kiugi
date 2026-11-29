using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class CanvasController : MonoBehaviour
{
    public enum CanvasState
    {
        None = -1,
        Main,
        Skill,
        Reincarnation,
        Setting
    }

    [Serializable]
    private sealed class ViewEntry
    {
        [SerializeField] private CanvasState state;
        [SerializeField] private UI_Base prefab;

        public CanvasState State => state;
        public UI_Base Instance { get; private set; }

        public void Initialize(CanvasController owner)
        {
            Instance = Instantiate(prefab, owner.transform, false);
            Instance.name = prefab.name;
            Instance.gameObject.SetActive(false);
            Instance.Init(owner);
        }
    }

    [SerializeField] private CanvasState initialState = CanvasState.Main;
    [SerializeField] private List<ViewEntry> views = new();

    private readonly Dictionary<CanvasState, ViewEntry> viewByState = new();
    private ViewEntry currentEntry;
    private CanvasState? pendingState;
    private bool isTransitioning;
    private UI_Navigation navigation;

    public CanvasState CurrentState { get; private set; } = CanvasState.None;
    public CanvasState PreviousState { get; private set; } = CanvasState.None;

    private void Awake()
    {
        foreach (ViewEntry entry in views)
        {
            viewByState.Add(entry.State, entry);
            entry.Initialize(this);
        }

        navigation = GetComponentInChildren<UI_Navigation>(true);
        navigation.Init(this);
        navigation.SetCurrentState(CanvasState.None);
        navigation.transform.SetAsLastSibling();
    }

    private void Start()
    {
        RequestStateChange(initialState);
    }

    // 진행 중인 전환을 마친 후 가장 최근 요청을 처리한다.
    public void RequestStateChange(CanvasState nextState)
    {
        if (!isTransitioning && CurrentState == nextState)
        {
            return;
        }

        pendingState = nextState;
        if (!isTransitioning)
        {
            isTransitioning = true;
            StartCoroutine(ProcessStateRequests());
        }
    }

    private IEnumerator ProcessStateRequests()
    {
        while (pendingState.HasValue)
        {
            CanvasState nextState = pendingState.Value;
            pendingState = null;
            if (CurrentState != nextState)
            {
                yield return ChangeState(nextState);
            }
        }

        isTransitioning = false;
    }

    private IEnumerator ChangeState(CanvasState nextState)
    {
        ViewEntry nextEntry = nextState == CanvasState.None ? null : viewByState[nextState];

        if (currentEntry != null)
        {
            yield return currentEntry.Instance.Hide();
        }

        currentEntry = nextEntry;
        PreviousState = CurrentState;
        CurrentState = nextState;
        navigation.SetCurrentState(nextState);

        if (currentEntry != null)
        {
            yield return currentEntry.Instance.Show();
        }
    }
}
