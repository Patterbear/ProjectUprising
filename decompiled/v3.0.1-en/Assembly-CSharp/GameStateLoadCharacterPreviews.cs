using System;
using System.Collections;
using EB.Sparx;

// Token: 0x02000561 RID: 1377
[GameState(eGameState.LoadCharacterPreviews)]
public class GameStateLoadCharacterPreviews : GameState
{
	// Token: 0x06002BF6 RID: 11254 RVA: 0x001003F4 File Offset: 0x000FE5F4
	public override IEnumerator Start(eGameState oldStateEnum, Action onReady)
	{
		this.LoadCharacterPreviews();
		onReady();
		yield break;
	}

	// Token: 0x06002BF7 RID: 11255 RVA: 0x00100420 File Offset: 0x000FE620
	public override void End(GameState newState, Action onComplete)
	{
		base.End(newState, onComplete);
		onComplete();
	}

	// Token: 0x06002BF8 RID: 11256 RVA: 0x00100430 File Offset: 0x000FE630
	private void LoadCharacterPreviews()
	{
		CharacterManager.Instance.GetAllCharacters(new Action<eResponseCode>(this.OnCharacterPreviewsLoaded));
	}

	// Token: 0x06002BF9 RID: 11257 RVA: 0x00100448 File Offset: 0x000FE648
	private void OnCharacterPreviewsLoaded(eResponseCode response)
	{
		if (response != eResponseCode.Success)
		{
			UIModalModel model = new UIModalModel();
			model.visualStyle = eModalVisualStyle.GeneralConfirmation;
			model.ShowOverLoadingScreen();
			model.textBody = "ID_UI_COULD_NOT_LOAD_CHARACTERS";
			model.buttons[eModalButtons.Accept].text = "ID_SPARX_CONTENT_RETRY";
			model.closeWindowOnAnswer = false;
			model.action = delegate(eModalButtons button)
			{
				if (button == eModalButtons.Accept)
				{
					model.CloseModalWindow();
					this.LoadCharacterPreviews();
				}
			};
			UIModalWindow uimodalWindow = model.CreateAndShow();
			uimodalWindow.SetButtonsEnabled(eModalButtons.Cancel, false);
		}
		else
		{
			GameState.Mgr.SetGameState<GameStateCharacterSelector>(null);
		}
	}
}
