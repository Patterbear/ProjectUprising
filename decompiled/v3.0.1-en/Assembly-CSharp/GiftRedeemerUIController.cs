using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000996 RID: 2454
public class GiftRedeemerUIController : MonoBehaviour
{
	// Token: 0x06004A53 RID: 19027 RVA: 0x0017F5E0 File Offset: 0x0017D7E0
	private void Start()
	{
		this._prizeManager = Hub.Instance.GetManager<PrizeManager>();
		this._notifManager = Hub.Instance.GetManager<CharacterNotificationManager>();
	}

	// Token: 0x06004A54 RID: 19028 RVA: 0x0017F610 File Offset: 0x0017D810
	private void OnDestroy()
	{
		if (this._notifManager != null)
		{
			CharacterNotificationManager notifManager = this._notifManager;
			notifManager.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Remove(notifManager.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritsChanged));
		}
	}

	// Token: 0x06004A55 RID: 19029 RVA: 0x0017F650 File Offset: 0x0017D850
	public void SetRedeemer(PrizeData prize)
	{
		this._prize = prize;
		this._redeemer = prize.ToRedeemer();
		RewardIcon.Create(this.giftIconHolder, this._redeemer, false, false);
		this.giftName.LiteralText = this._redeemer.GetLocalizedPrizeName();
		this.redeemBtn.isEnabled = !prize.IsClaimed;
	}

	// Token: 0x06004A56 RID: 19030 RVA: 0x0017F6B0 File Offset: 0x0017D8B0
	public void OnRedeemBtnClick()
	{
		MailMessageUIController controller = NGUITools.FindInParents<MailMessageUIController>(base.gameObject);
		PlayerController x = global::PlayerManager.LocalPlayerController();
		if (controller == null || !controller.canRedeem || x == null)
		{
			return;
		}
		if (this._prize.Type == PrizeData.PrizeType.Stamp)
		{
			SparxFusionLoginRewardsManager manager = Hub.Instance.GetManager<SparxFusionLoginRewardsManager>();
			if (manager.MonthlyBoard == null || manager.MonthlyBoard.Progress >= 27)
			{
				UIModalModel.ShowDialog("ID_UI_ERROR", "ID_UI_Cant_Redeem_Stamp", null, false, true, true);
				return;
			}
		}
		SparxAPI.ShowLoadingSpinner();
		controller.canRedeem = false;
		CharacterNotificationManager notifManager = this._notifManager;
		notifManager.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Combine(notifManager.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritsChanged));
		CharacterNotificationManager notifManager2 = this._notifManager;
		notifManager2.OnInventoryChanged = (EB.Action<InventoryChangedData>)Delegate.Combine(notifManager2.OnInventoryChanged, new EB.Action<InventoryChangedData>(this.OnInventoryChanged));
		this._prizesReceived.Clear();
		this._numPrizesWaitedFor = this._prize.Quantity;
		this._prizeManager.Claim(this._prize.PrizeId, delegate(eResponseCode response, Hashtable result)
		{
			if (response != eResponseCode.Success)
			{
				SparxAPI.HideLoadingSpinner();
				UnityEngine.Debug.LogError(response);
				return;
			}
			if (this._prize != null)
			{
				this._prize.IsClaimed = true;
			}
			if (controller != null)
			{
				controller.canRedeem = true;
				controller.UpdateDeleteBtn();
			}
			if (this.redeemBtn != null)
			{
				this.redeemBtn.isEnabled = false;
			}
			if (this._prize.Type.IsItem() || this._prize.Type.IsEquipmentLootList() || this._prize.Type.IsSpirit() || this._prize.Type.IsLootList())
			{
				this.StartCoroutine(this.WaitForPrize());
				return;
			}
			this._numPrizesWaitedFor = 0;
			SparxAPI.HideLoadingSpinner();
			CharacterNotificationManager notifManager3 = this._notifManager;
			notifManager3.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Remove(notifManager3.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritsChanged));
			CharacterNotificationManager notifManager4 = this._notifManager;
			notifManager4.OnInventoryChanged = (EB.Action<InventoryChangedData>)Delegate.Remove(notifManager4.OnInventoryChanged, new EB.Action<InventoryChangedData>(this.OnInventoryChanged));
			if (this._prize.Type == PrizeData.PrizeType.Stamp)
			{
				ArrayList arrayList = Dot.Array("results", result, new ArrayList());
				SparxFusionLoginRewardsManager manager2 = Hub.Instance.GetManager<SparxFusionLoginRewardsManager>();
				manager2.UpdateBoardsProgress(arrayList[0] as Hashtable);
				UICalendarContainer uicalendarContainer = UICalendarContainer.ShowCalendar(true);
				if (uicalendarContainer != null)
				{
					uicalendarContainer.fromMakeupStamp = true;
				}
				Hub.Instance.GetManager<InventoryManager>().Sync();
				return;
			}
			this.ShowRedeemConfirm();
		});
	}

	// Token: 0x06004A57 RID: 19031 RVA: 0x0017F7FC File Offset: 0x0017D9FC
	private void ShowRedeemConfirm()
	{
		if (this._prizesReceived.Count > 0)
		{
			StoryQuestLineRewardsModalModel storyQuestLineRewardsModalModel = new StoryQuestLineRewardsModalModel(this._prizesReceived, string.Empty, false, GlobalStringData.GetLocalizedString("ID_UI_PRIZES", true));
			storyQuestLineRewardsModalModel.CreateAndShow();
		}
		else
		{
			UIModalRedeemConfirmModel uimodalRedeemConfirmModel = new UIModalRedeemConfirmModel(this._redeemer);
			uimodalRedeemConfirmModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
			switch (this._prize.Type)
			{
			case PrizeData.PrizeType.CharacterInventorySlots:
				uimodalRedeemConfirmModel.textBody = "ID_UI_BEEN_ADDED_TO_EQUIPMENT_STORE";
				goto IL_C5;
			case PrizeData.PrizeType.CharacterSpiritInventorySlots:
				uimodalRedeemConfirmModel.textBody = "ID_UI_BEEN_ADDED_TO_SPIRIT_STORE";
				goto IL_C5;
			case PrizeData.PrizeType.CharacterTitle:
				uimodalRedeemConfirmModel.textBody = "ID_UI_BEEN_ADDED_TO_TITLE_STORE";
				goto IL_C5;
			}
			uimodalRedeemConfirmModel.textBody = "ID_UI_ADDED_TO_INVENTORY";
			IL_C5:
			uimodalRedeemConfirmModel.CreateAndShow();
		}
	}

	// Token: 0x06004A58 RID: 19032 RVA: 0x0017F8D8 File Offset: 0x0017DAD8
	private void ShowInventoryFullWarning()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textBody = "ID_UI_MODAL_NOTENOUGHINVENTORYSPACE";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		uimodalModel.CreateAndShow();
	}

	// Token: 0x06004A59 RID: 19033 RVA: 0x0017F91C File Offset: 0x0017DB1C
	private void OnInventoryChanged(InventoryChangedData changeData)
	{
		this._numPrizesWaitedFor -= changeData.Quantity;
		if (changeData.NewItem != null)
		{
			ItemInstance itemInstance = ItemInstance.FromHashtable(changeData.NewItem);
			if (itemInstance != null)
			{
				RedeemerItem item = new RedeemerItem("characterequipment", JSON.Stringify(changeData.NewItem), 1, null);
				for (int i = 0; i < changeData.Quantity; i++)
				{
					this._prizesReceived.Add(item);
				}
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.MarkItemAsNew(itemInstance);
			}
			else
			{
				DebugSystem.LogError("Received an invalid item gift: " + JSON.Stringify(changeData.NewItem));
			}
		}
		if (this._numPrizesWaitedFor <= 0)
		{
			this.ShowRedeemConfirm();
			SparxAPI.HideLoadingSpinner();
			CharacterNotificationManager notifManager = this._notifManager;
			notifManager.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Remove(notifManager.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritsChanged));
			CharacterNotificationManager notifManager2 = this._notifManager;
			notifManager2.OnInventoryChanged = (EB.Action<InventoryChangedData>)Delegate.Remove(notifManager2.OnInventoryChanged, new EB.Action<InventoryChangedData>(this.OnInventoryChanged));
		}
	}

	// Token: 0x06004A5A RID: 19034 RVA: 0x0017FA30 File Offset: 0x0017DC30
	private void OnSpiritsChanged(SpiritsChangedData data)
	{
		this._numPrizesWaitedFor--;
		if (data.NewSpirit != null)
		{
			SpiritInstance spiritInstance = SpiritInstance.FromHashtable(data.NewSpirit, null);
			if (spiritInstance != null)
			{
				RedeemerItem item = new RedeemerItem("characterspirit", JSON.Stringify(data.NewSpirit), 1, null);
				this._prizesReceived.Add(item);
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.MarkSpiritAsNew(spiritInstance);
			}
			else
			{
				DebugSystem.LogError("Received an invalid spirit gift: " + JSON.Stringify(data.NewSpirit));
			}
		}
		if (this._numPrizesWaitedFor <= 0)
		{
			this.ShowRedeemConfirm();
			SparxAPI.HideLoadingSpinner();
			CharacterNotificationManager notifManager = this._notifManager;
			notifManager.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Remove(notifManager.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritsChanged));
			CharacterNotificationManager notifManager2 = this._notifManager;
			notifManager2.OnInventoryChanged = (EB.Action<InventoryChangedData>)Delegate.Remove(notifManager2.OnInventoryChanged, new EB.Action<InventoryChangedData>(this.OnInventoryChanged));
		}
	}

	// Token: 0x06004A5B RID: 19035 RVA: 0x0017FB28 File Offset: 0x0017DD28
	private IEnumerator WaitForPrize()
	{
		yield return new WaitForSeconds(10f);
		if (this._numPrizesWaitedFor > 0)
		{
			UnityEngine.Debug.LogWarning("Timed out while waiting for prizes");
			SparxAPI.HideLoadingSpinner();
			this._numPrizesWaitedFor = 0;
			this.ShowRedeemConfirm();
			CharacterNotificationManager notifManager = this._notifManager;
			notifManager.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Remove(notifManager.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritsChanged));
			CharacterNotificationManager notifManager2 = this._notifManager;
			notifManager2.OnInventoryChanged = (EB.Action<InventoryChangedData>)Delegate.Remove(notifManager2.OnInventoryChanged, new EB.Action<InventoryChangedData>(this.OnInventoryChanged));
		}
		yield break;
	}

	// Token: 0x04004F6E RID: 20334
	public GameObject giftIconHolder;

	// Token: 0x04004F6F RID: 20335
	public UILabel giftName;

	// Token: 0x04004F70 RID: 20336
	public UIButton redeemBtn;

	// Token: 0x04004F71 RID: 20337
	private PrizeManager _prizeManager;

	// Token: 0x04004F72 RID: 20338
	private PrizeData _prize;

	// Token: 0x04004F73 RID: 20339
	private RedeemerItem _redeemer;

	// Token: 0x04004F74 RID: 20340
	private CharacterNotificationManager _notifManager;

	// Token: 0x04004F75 RID: 20341
	private int _numPrizesWaitedFor;

	// Token: 0x04004F76 RID: 20342
	private List<RedeemerItem> _prizesReceived = new List<RedeemerItem>();
}
