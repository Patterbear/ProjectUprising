using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A23 RID: 2595
public class UIModalModel
{
	// Token: 0x06004EF6 RID: 20214 RVA: 0x00196384 File Offset: 0x00194584
	public UIModalModel()
	{
		this.buttons = new Dictionary<eModalButtons, UIModalModel.ButtonData>();
		eModalButtons[] array = (eModalButtons[])Enum.GetValues(typeof(eModalButtons));
		for (int i = 0; i < array.Length; i++)
		{
			this.buttons.Add(array[i], new UIModalModel.ButtonData());
			if (array[i] == eModalButtons.Cancel)
			{
				this.buttons[array[i]].color = eButtonColor.Red;
			}
		}
	}

	// Token: 0x06004EF7 RID: 20215 RVA: 0x00196434 File Offset: 0x00194634
	public UIModalModel(string prefabName) : this()
	{
		this.visualStyle = eModalVisualStyle.Custom;
		this.prefabName = prefabName;
	}

	// Token: 0x17000CD8 RID: 3288
	// (get) Token: 0x06004EF8 RID: 20216 RVA: 0x0019644C File Offset: 0x0019464C
	public virtual eModalVisualStyle VisualStyle
	{
		get
		{
			return this.visualStyle;
		}
	}

	// Token: 0x17000CD9 RID: 3289
	// (get) Token: 0x06004EF9 RID: 20217 RVA: 0x00196454 File Offset: 0x00194654
	// (set) Token: 0x06004EFA RID: 20218 RVA: 0x0019645C File Offset: 0x0019465C
	public Window Window { get; private set; }

	// Token: 0x17000CDA RID: 3290
	// (get) Token: 0x06004EFB RID: 20219 RVA: 0x00196468 File Offset: 0x00194668
	public GameObject ModalWindowObj
	{
		get
		{
			return this.Window.windowObject;
		}
	}

	// Token: 0x17000CDB RID: 3291
	// (set) Token: 0x06004EFC RID: 20220 RVA: 0x00196478 File Offset: 0x00194678
	public string PreLocalizedTextBody
	{
		set
		{
			this.textBody = value;
			this.hasTextBodyBeenPreLocalized = true;
		}
	}

	// Token: 0x17000CDC RID: 3292
	// (set) Token: 0x06004EFD RID: 20221 RVA: 0x00196488 File Offset: 0x00194688
	public string PreLocalizedTextTitle
	{
		set
		{
			this.textTitle = value;
			this.hasTextTitleBeenPreLocalized = true;
		}
	}

	// Token: 0x06004EFE RID: 20222 RVA: 0x00196498 File Offset: 0x00194698
	public static void ShowDialog(string title, string body, UIModalModel.OnButtonClick action, bool canSayNo = false, bool localizeTitle = true, bool localizeBody = true)
	{
		new UIModalModel
		{
			textTitle = title,
			hasTextTitleBeenPreLocalized = !localizeTitle,
			textBody = body,
			hasTextBodyBeenPreLocalized = !localizeBody,
			visualStyle = ((!canSayNo) ? eModalVisualStyle.GeneralConfirmation : eModalVisualStyle.GeneralDialogue),
			action = action
		}.CreateAndShow();
	}

	// Token: 0x06004EFF RID: 20223 RVA: 0x001964F0 File Offset: 0x001946F0
	public static void ShowNotification(string title, string body, float seconds = 3f, bool localizeTitle = true, bool localizeBody = true)
	{
		new UIModalModel
		{
			textTitle = title,
			hasTextTitleBeenPreLocalized = !localizeTitle,
			textBody = body,
			hasTextBodyBeenPreLocalized = !localizeBody,
			visualStyle = eModalVisualStyle.ToastNotification,
			queued = true,
			duration = seconds
		}.CreateAndShow();
	}

	// Token: 0x06004F00 RID: 20224 RVA: 0x00196544 File Offset: 0x00194744
	public void CloseModalWindow()
	{
		UIWindowingSystem.Instance.CloseWindow(this.Window, true);
	}

	// Token: 0x06004F01 RID: 20225 RVA: 0x00196558 File Offset: 0x00194758
	public void ShowOverLoadingScreen()
	{
		this.manualDepth = new int?(6000);
		this.forceOverLoadingScreen = true;
	}

	// Token: 0x06004F02 RID: 20226 RVA: 0x00196574 File Offset: 0x00194774
	public virtual UIModalWindow CreateAndShow()
	{
		string text = "UIPrefabs/GlobalUI_Elements/UI_GeneralDialogue";
		switch (this.VisualStyle)
		{
		case eModalVisualStyle.Ability:
			text = "UIPrefabs/GlobalUI_Elements/UI_AbilityDialogue";
			break;
		case eModalVisualStyle.Victory:
			text = "UIPrefabs/General/UI_DungeonResults_Success";
			break;
		case eModalVisualStyle.ConfirmPurchase:
			text = "UIPrefabs/General/UI_PurchaseConfirmation";
			this.buttons[eModalButtons.Accept].color = eButtonColor.Green;
			break;
		case eModalVisualStyle.GeneralConfirmation:
			text = "UIPrefabs/GlobalUI_Elements/UI_GeneralConfirmation";
			break;
		case eModalVisualStyle.Failure:
			text = "UIPrefabs/General/UI_DungeonResults_Failed";
			this.buttons[eModalButtons.Accept].color = eButtonColor.Green;
			this.buttons[eModalButtons.Decline].color = eButtonColor.Red;
			this.buttons[eModalButtons.Cancel].color = eButtonColor.Blue;
			break;
		case eModalVisualStyle.ToastDialogue:
			text = "UIPrefabs/GlobalUI_Elements/UI_GeneralDialogueToast";
			break;
		case eModalVisualStyle.ShopPackage:
			text = "UIPrefabs/GlobalUI_Elements/UI_ShopPackageDialogue";
			this.buttons[eModalButtons.Accept].color = eButtonColor.Green;
			break;
		case eModalVisualStyle.RedeemConfirmation:
			text = "UIPrefabs/GlobalUI_Elements/UI_ConfirmationRedeemed";
			break;
		case eModalVisualStyle.GeneralDialogue_WithHelp:
			text = "UIPrefabs/GlobalUI_Elements/UI_GeneralDialogue_WithHelp";
			break;
		case eModalVisualStyle.GeneralDialogue_2Buttons:
			text = "UIPrefabs/GlobalUI_Elements/UI_GeneralDialogue_2Buttons";
			break;
		case eModalVisualStyle.AccountSelection:
			text = "UIPrefabs/GlobalUI_Elements/UI_AccountSelectionDialogue";
			break;
		case eModalVisualStyle.AbilitySlotUnlock:
			text = "UIPrefabs/GlobalUI_Elements/UI_AbilitySlotUnlockDialogue";
			break;
		case eModalVisualStyle.TreasureDialogue:
			text = "UIPrefabs/GlobalUI_Elements/UI_TreasureDialogue_Container";
			break;
		case eModalVisualStyle.BlockerDialog:
			text = "UIPrefabs/General/UI_DialogScreenBlocker";
			break;
		case eModalVisualStyle.ToSDialog:
			text = "UIPrefabs/GlobalUI_Elements/UI_ToSDialogue";
			break;
		case eModalVisualStyle.LoginPrizeDialog:
			text = "UIPrefabs/LoginBonus/UI_BonusModal_Container";
			break;
		case eModalVisualStyle.LoginReminderDialog:
			text = "UIPrefabs/LoginBonus/UI_LoginReminder_Container";
			break;
		case eModalVisualStyle.SpiritRealmDiscovery:
			text = "UIPrefabs/SpiritRealm/UI_RealmDiscoveryBriefing_Container";
			break;
		case eModalVisualStyle.SpiritMissionResults:
			text = "UIPrefabs/Crew/UI_CrewRunResults_Container";
			break;
		case eModalVisualStyle.GooglePlayLoginConfirm:
			text = "UIPrefabs/GlobalUI_Elements/UI_GoogleLoginConfirm";
			break;
		case eModalVisualStyle.ConfirmationWithWings:
			text = "UIPrefabs/Factions/UI_RankUpModal_Container";
			break;
		case eModalVisualStyle.ConfirmationWithIcon:
			text = "UIPrefabs/Factions/UI_RankChangeModal_Container";
			break;
		case eModalVisualStyle.CrewNotification:
			text = "UIPrefabs/Crew/UI_CrewNotification";
			break;
		case eModalVisualStyle.CrewConfirmation:
			text = "UIPrefabs/Crew/UI_CrewConfirmation";
			break;
		case eModalVisualStyle.CrewWarning:
			text = "UIPrefabs/Crew/UI_CrewWarning";
			break;
		case eModalVisualStyle.BlueprintValid:
			text = "UIPrefabs/Crew/UI_BlueprintValid";
			break;
		case eModalVisualStyle.BlueprintInvalid:
			text = "UIPrefabs/Crew/UI_BlueprintInvalid";
			break;
		case eModalVisualStyle.Description:
			text = "UIPrefabs/SectorMap/UI_Description_Container";
			break;
		case eModalVisualStyle.ToastNotification:
			text = "UIPrefabs/GlobalUI_Elements/UI_GeneralToastNotification_Container";
			break;
		case eModalVisualStyle.ToastIcon:
			text = "UIPrefabs/GlobalUI_Elements/UI_GeneralToastIcon_Container";
			break;
		case eModalVisualStyle.StoryQuestLineRewards:
			text = GlobalStoryData.Instance.rewardsUI.PathWithoutExtension;
			break;
		case eModalVisualStyle.MetapowerBreakdown:
			text = "UIPrefabs/UI_StoryManager/UI_PlayerRating_Container";
			break;
		case eModalVisualStyle.PossibleLoot:
			text = "UIPrefabs/UI_StoryManager/UI_PossibleLoot_Container";
			break;
		case eModalVisualStyle.RateUs:
			text = "UIPrefabs/General/UI_RateUs_Container";
			break;
		case eModalVisualStyle.ArmoryRewards:
			text = "UIPrefabs/Armory/UI_ArmoryRewards_Container";
			break;
		case eModalVisualStyle.LoggedOutConfirm:
			text = "UIPrefabs/GlobalUI_Elements/UI_LoggedOut_Modal";
			break;
		case eModalVisualStyle.SocialSpaceTravel:
			text = "UIPrefabs/SectorMap/UI_LandingConfirmation_Container";
			break;
		case eModalVisualStyle.ArmoryCollection:
			text = "UIPrefabs/Armory/UI_ArmoryCollection_Container";
			break;
		case eModalVisualStyle.ArmorySetCompletion:
			text = "UIPrefabs/Armory/UI_ArmorySetCompletion_Container";
			break;
		case eModalVisualStyle.SpiritMissionSetResults:
			text = "UIPrefabs/Crew/UI_CrewClaimAll_Container";
			break;
		case eModalVisualStyle.Custom:
			text = this.prefabName;
			break;
		case eModalVisualStyle.CrewDead:
			text = "UIPrefabs/Crew/UI_CrewDead";
			break;
		case eModalVisualStyle.SellStackedItems:
			text = "UIPrefabs/Recipes/UI_SellStacked_Container";
			break;
		case eModalVisualStyle.InlineBuy:
			text = "UIPrefabs/GlobalUI_Elements/UI_InlineBuy_Popup";
			break;
		}
		GameObject gameObject;
		if (this.visualStyle == eModalVisualStyle.ToastDialogue || this.visualStyle == eModalVisualStyle.ToastNotification || this.visualStyle == eModalVisualStyle.ToastIcon)
		{
			gameObject = UIHierarchyHelper.Instance.LoadAndPlace(text, UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Top), this.forceOverLoadingScreen);
		}
		else
		{
			gameObject = UIHierarchyHelper.Instance.LoadAndPlace(text, UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center), this.forceOverLoadingScreen);
		}
		if (gameObject == null)
		{
			DebugSystem.LogWarning("Could not display modal: " + text);
			DebugSystem.LogWarning(this.textBody);
			return null;
		}
		UIModalWindow component = gameObject.GetComponent<UIModalWindow>();
		this.Show(component);
		return component;
	}

	// Token: 0x06004F03 RID: 20227 RVA: 0x00196930 File Offset: 0x00194B30
	public void Show(UIModalWindow styleHelper)
	{
		if (null != styleHelper)
		{
			this.Window = styleHelper.Window;
			styleHelper.SetModel(this);
			if (this.canAutoEnstack)
			{
				styleHelper.Open();
			}
		}
		else
		{
			DebugSystem.LogWarning("No UIModalWindow Script attached to the window Obj");
		}
	}

	// Token: 0x06004F04 RID: 20228 RVA: 0x0019697C File Offset: 0x00194B7C
	public IEnumerator WaitForClose()
	{
		while (this.Window != null && this.Window.IsOpen())
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x0400538C RID: 21388
	public eModalVisualStyle visualStyle;

	// Token: 0x0400538D RID: 21389
	public string prefabName;

	// Token: 0x0400538E RID: 21390
	public Dictionary<eModalButtons, UIModalModel.ButtonData> buttons;

	// Token: 0x0400538F RID: 21391
	public string textBody;

	// Token: 0x04005390 RID: 21392
	public bool hasTextBodyBeenPreLocalized;

	// Token: 0x04005391 RID: 21393
	public string textTitle;

	// Token: 0x04005392 RID: 21394
	public bool hasTextTitleBeenPreLocalized;

	// Token: 0x04005393 RID: 21395
	public string iconTexture;

	// Token: 0x04005394 RID: 21396
	public string iconSprite;

	// Token: 0x04005395 RID: 21397
	public Color iconTint = Color.white;

	// Token: 0x04005396 RID: 21398
	public bool canAutoBackstack = true;

	// Token: 0x04005397 RID: 21399
	public bool canAutoEnstack = true;

	// Token: 0x04005398 RID: 21400
	public bool queued;

	// Token: 0x04005399 RID: 21401
	public bool forceOverLoadingScreen;

	// Token: 0x0400539A RID: 21402
	public bool closeWindowOnAnswer = true;

	// Token: 0x0400539B RID: 21403
	public bool cancelNoButton;

	// Token: 0x0400539C RID: 21404
	public bool dynamicButtonColor = UIConstants.DefaultDynamicButtonColoring;

	// Token: 0x0400539D RID: 21405
	public float duration = -1f;

	// Token: 0x0400539E RID: 21406
	public int? manualDepth;

	// Token: 0x0400539F RID: 21407
	public UIModalModel.OnButtonClick action;

	// Token: 0x02000A24 RID: 2596
	public class ButtonData
	{
		// Token: 0x17000CDD RID: 3293
		// (set) Token: 0x06004F06 RID: 20230 RVA: 0x001969A8 File Offset: 0x00194BA8
		public string PreLocalizedText
		{
			set
			{
				this.text = value;
				this.hasTextBeenPreLocalized = true;
			}
		}

		// Token: 0x040053A1 RID: 21409
		public string text;

		// Token: 0x040053A2 RID: 21410
		public bool hasTextBeenPreLocalized;

		// Token: 0x040053A3 RID: 21411
		public eButtonColor color;

		// Token: 0x040053A4 RID: 21412
		public bool isEnabled = true;
	}

	// Token: 0x02000BA1 RID: 2977
	// (Invoke) Token: 0x060059C0 RID: 22976
	public delegate void OnButtonClick(eModalButtons button);
}
