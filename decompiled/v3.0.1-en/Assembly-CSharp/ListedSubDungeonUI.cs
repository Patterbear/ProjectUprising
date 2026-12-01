using System;
using UnityEngine;

// Token: 0x02000974 RID: 2420
public class ListedSubDungeonUI : MonoBehaviour
{
	// Token: 0x06004906 RID: 18694 RVA: 0x00178B58 File Offset: 0x00176D58
	public void SetDungeon(DungeonModel dungeon, int endTime)
	{
	}

	// Token: 0x06004907 RID: 18695 RVA: 0x00178B5C File Offset: 0x00176D5C
	public void OpenDungeonReadyScreen()
	{
	}

	// Token: 0x06004908 RID: 18696 RVA: 0x00178B60 File Offset: 0x00176D60
	private void ShowEventEndedNotification()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textBody = "ID_UI_MODAL_DUNGEON_EVENT_HAS_ENDED";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		uimodalModel.action = delegate(eModalButtons button)
		{
			UIUtils.CloseParentWindow(base.gameObject);
		};
		uimodalModel.CreateAndShow();
	}

	// Token: 0x04004E31 RID: 20017
	private const string DefaultBackground = "BG_Panel_Gray";

	// Token: 0x04004E32 RID: 20018
	private const string HighlightedBackground = "BG_Panel_TownHighlighted";

	// Token: 0x04004E33 RID: 20019
	private const string UnlockVFXPrefab = "Bundles/VFX/FX_UI_Buttons/FX_UI_DungeonPanel_Lock";

	// Token: 0x04004E34 RID: 20020
	public UISprite completionStatusSprite;

	// Token: 0x04004E35 RID: 20021
	public UILabel dungeonNameLabel;

	// Token: 0x04004E36 RID: 20022
	public UILabel reqStaminaLabel;

	// Token: 0x04004E37 RID: 20023
	public UILabel reqLevelLabel;

	// Token: 0x04004E38 RID: 20024
	public UISprite[] difficultyIndicators;

	// Token: 0x04004E39 RID: 20025
	public UISprite dungeonElement;

	// Token: 0x04004E3A RID: 20026
	public UIButton enterButton;

	// Token: 0x04004E3B RID: 20027
	public UILabel enterButtonLabel;

	// Token: 0x04004E3C RID: 20028
	public UISprite backgroundSprite;

	// Token: 0x04004E3D RID: 20029
	public UITweener highlightStatusTweener;
}
