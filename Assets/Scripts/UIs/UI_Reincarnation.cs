using System.Collections;

public sealed class UI_Reincarnation : UI_Base
{
    protected override void OnInit()
    {
    }

    protected override IEnumerator OnShow()
    {
        // TODO: 하위 패널별 PanelAnimator.Show를 호출하고 등장 순서와 완료 대기를 조율한다.
        yield break;
    }

    protected override IEnumerator OnHide()
    {
        // TODO: 하위 패널별 PanelAnimator.Hide를 호출하고 퇴장 순서와 완료 대기를 조율한다.
        yield break;
    }
}
