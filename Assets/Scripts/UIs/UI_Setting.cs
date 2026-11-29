using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public sealed class UI_Setting : UI_Base
{
    private enum Sliders
    {
        MasterVolumeSlider,
        SFXVolumeSlider,
        BGMVolumeSlider
    }

    private enum Buttons
    {
        ResetSaveButton,
        ExitGameButton
    }

    protected override void OnInit()
    {
        Bind<Slider>(typeof(Sliders));
        Bind<Button>(typeof(Buttons));

        GetUI<Slider>((int)Sliders.MasterVolumeSlider).onValueChanged.AddListener(
            value => GameManager.Instance.Utility.Audio.SetMasterVolume(value));
        GetUI<Slider>((int)Sliders.SFXVolumeSlider).onValueChanged.AddListener(
            value => GameManager.Instance.Utility.Audio.SetSFXVolume(value));
        GetUI<Slider>((int)Sliders.BGMVolumeSlider).onValueChanged.AddListener(
            value => GameManager.Instance.Utility.Audio.SetBGMVolume(value));

        GetButton((int)Buttons.ResetSaveButton).onClick.AddListener(OnClickResetSave);
        GetButton((int)Buttons.ExitGameButton).onClick.AddListener(
            () => Application.Quit());
    }

    private void OnClickResetSave()
    {
        GameManager.Instance.Utility.Save.ResetSave();
        Owner.RequestStateChange(CanvasController.CanvasState.Main);
        FindFirstObjectByType<StageController>().StartStage(1);
    }

    protected override IEnumerator OnShow()
    {
        AudioManager audio = GameManager.Instance.Utility.Audio;
        GetUI<Slider>((int)Sliders.MasterVolumeSlider).SetValueWithoutNotify(audio.MasterVolume);
        GetUI<Slider>((int)Sliders.SFXVolumeSlider).SetValueWithoutNotify(audio.SFXVolume);
        GetUI<Slider>((int)Sliders.BGMVolumeSlider).SetValueWithoutNotify(audio.BGMVolume);

        // TODO: 하위 패널별 PanelAnimator.Show를 호출하고 등장 순서와 완료 대기를 조율한다.
        yield break;
    }

    protected override IEnumerator OnHide()
    {
        // TODO: 하위 패널별 PanelAnimator.Hide를 호출하고 퇴장 순서와 완료 대기를 조율한다.
        yield break;
    }
}
