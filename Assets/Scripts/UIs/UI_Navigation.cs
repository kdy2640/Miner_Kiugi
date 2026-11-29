using UnityEngine;
using UnityEngine.UI;

public sealed class UI_Navigation : UI_Base
{
    private enum Buttons
    {
        ShopButton,
        SkillButton,
        MainButton,
        ReincarnationButton,
        SettingButton
    }

    private readonly ColorBlock[] normalColors = new ColorBlock[5];
    private readonly Vector2[] normalPositions = new Vector2[5];

    protected override void OnInit()
    {
        Bind<Button>(typeof(Buttons));
        for (int i = 0; i < normalColors.Length; i++)
        {
            normalColors[i] = GetButton(i).colors;
            normalPositions[i] = ((RectTransform)GetButton(i).transform).anchoredPosition;
            GetButton(i).onClick.AddListener(
                () => GameManager.Instance.Utility.Audio.PlaySFX(SFXType.Global_ButtonClick));
        }

        GetButton((int)Buttons.ShopButton).interactable = false;
        GetButton((int)Buttons.SkillButton).onClick.AddListener(
            () => Owner.RequestStateChange(CanvasController.CanvasState.Skill));
        GetButton((int)Buttons.MainButton).onClick.AddListener(
            () => Owner.RequestStateChange(CanvasController.CanvasState.Main));
        GetButton((int)Buttons.ReincarnationButton).onClick.AddListener(
            () => Owner.RequestStateChange(CanvasController.CanvasState.Reincarnation));
        GetButton((int)Buttons.SettingButton).onClick.AddListener(
            () => Owner.RequestStateChange(CanvasController.CanvasState.Setting));
    }

    public void SetCurrentState(CanvasController.CanvasState state)
    {
        gameObject.SetActive(state != CanvasController.CanvasState.None);
        if (state == CanvasController.CanvasState.None)
        {
            return;
        }

        Buttons current = state switch
        {
            CanvasController.CanvasState.Main => Buttons.MainButton,
            CanvasController.CanvasState.Skill => Buttons.SkillButton,
            CanvasController.CanvasState.Reincarnation => Buttons.ReincarnationButton,
            CanvasController.CanvasState.Setting => Buttons.SettingButton,
            _ => Buttons.ShopButton
        };

        for (int i = 0; i < normalColors.Length; i++)
        {
            ColorBlock colors = normalColors[i];
            if (i == (int)current)
            {
                Color activeColor = current == Buttons.MainButton
                    ? new Color32(255, 178, 62, 255)
                    : new Color32(120, 180, 212, 255);
                colors.normalColor = activeColor;
                colors.highlightedColor = Color.Lerp(activeColor, Color.white, 0.15f);
                colors.selectedColor = activeColor;
            }

            GetButton(i).colors = colors;
            ((RectTransform)GetButton(i).transform).anchoredPosition =
                normalPositions[i] + (i == (int)current ? Vector2.up * 6f : Vector2.zero);
        }
    }
}
