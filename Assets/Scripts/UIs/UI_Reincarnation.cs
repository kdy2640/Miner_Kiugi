using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UI_Reincarnation : UI_Base
{
    private enum Buttons { ReincarnationButton }
    private enum Texts { RequirementText, RebirthRewardText }

    private StageController stage;
    private int displayedStage;
    private long displayedEarnedCurrency;

    protected override void OnInit()
    {
        Bind<Button>(typeof(Buttons));
        Bind<TextMeshProUGUI>(typeof(Texts));
        GetButton((int)Buttons.ReincarnationButton).onClick.AddListener(OnClickRebirth);
    }

    private void Start()
    {
        stage = FindFirstObjectByType<StageController>();
        Refresh();
    }

    private void Update()
    {
        PlayerSaveData player = GameManager.Instance.PlayerData;
        if (displayedStage != player.lastStage || displayedEarnedCurrency != player.earnedCurrency)
            Refresh();
    }

    private void OnClickRebirth()
    {
        SaveManager save = GameManager.Instance.Utility.Save;
        if (!save.ResetForRebirth())
            return;

        Owner.RequestStateChange(CanvasController.CanvasState.Main);
        stage.StartStage(1);
        save.SaveGame();
        Refresh();
    }

    private void Refresh()
    {
        PlayerSaveData player = GameManager.Instance.PlayerData;
        displayedStage = player.lastStage;
        displayedEarnedCurrency = player.earnedCurrency;
        int reward = (int)System.Math.Min(player.earnedCurrency / 1000, int.MaxValue);
        GetButton((int)Buttons.ReincarnationButton).interactable = player.lastStage >= 3;
        GetTextMeshPro((int)Texts.RequirementText).text = "스테이지 3 이상에 도달하면 환생할 수 있습니다.";
        GetTextMeshPro((int)Texts.RebirthRewardText).text =
            $"예상 보상 <sprite name=\"gem\"> {reward:N0} · 누적 돈 {player.earnedCurrency:N0}";
    }

    protected override IEnumerator OnShow()
    {
        Refresh();
        // TODO: 하위 패널별 PanelAnimator.Show를 호출하고 등장 순서와 완료 대기를 조율한다.
        yield break;
    }

    protected override IEnumerator OnHide()
    {
        // TODO: 하위 패널별 PanelAnimator.Hide를 호출하고 퇴장 순서와 완료 대기를 조율한다.
        yield break;
    }
}
