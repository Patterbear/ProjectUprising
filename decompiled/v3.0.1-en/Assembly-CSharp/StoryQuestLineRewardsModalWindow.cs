using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000A9D RID: 2717
public class StoryQuestLineRewardsModalWindow : UIModalWindow
{
	// Token: 0x140000E7 RID: 231
	// (add) Token: 0x0600537C RID: 21372 RVA: 0x001AEC6C File Offset: 0x001ACE6C
	// (remove) Token: 0x0600537D RID: 21373 RVA: 0x001AEC88 File Offset: 0x001ACE88
	public event Action ContinueEvent;

	// Token: 0x17000D66 RID: 3430
	// (get) Token: 0x0600537E RID: 21374 RVA: 0x001AECA4 File Offset: 0x001ACEA4
	public override bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D67 RID: 3431
	// (get) Token: 0x0600537F RID: 21375 RVA: 0x001AECA8 File Offset: 0x001ACEA8
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06005380 RID: 21376 RVA: 0x001AECAC File Offset: 0x001ACEAC
	public override IEnumerator OnOpened()
	{
		this._ta = UITweener.Begin<TweenAlpha>(base.gameObject, UIModalWindow.TWEEN_TIME);
		this._ta.ignoreTimeScale = true;
		this._ts = UITweener.Begin<TweenScale>(base.gameObject, UIModalWindow.TWEEN_TIME);
		this._ts.ignoreTimeScale = true;
		yield return base.StartCoroutine(base.OnOpened());
		StoryQuestLineRewardsModalModel rewardsModel = this._model as StoryQuestLineRewardsModalModel;
		List<RedeemerItem> items = rewardsModel.redeemers;
		string localizedInstructions = rewardsModel.localizedInstructions;
		this.title.text = ((!(rewardsModel.textTitle == string.Empty)) ? rewardsModel.textTitle : "ID_UIPREFAB_Guaranteed_Payments");
		if (items != null && items.Count > 0)
		{
			NGUITools.SetActive(base.gameObject, true);
			if (this.redeemerWidget != null)
			{
				this.redeemerWidget.SetRedeemerItems(items, rewardsModel.useContainer);
				this.redeemerWidget.Animate(false);
			}
			if (this.prizeDescription != null)
			{
				if (items.Count == 1)
				{
					this.prizeDescription.LiteralText = items[0].GetLocalizedPrizeName();
				}
				else
				{
					this.prizeDescription.LiteralText = string.Empty;
				}
			}
		}
		this.instructions.LiteralText = localizedInstructions;
		yield break;
	}

	// Token: 0x06005381 RID: 21377 RVA: 0x001AECC8 File Offset: 0x001ACEC8
	public void OnEnable()
	{
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
	}

	// Token: 0x06005382 RID: 21378 RVA: 0x001AECE4 File Offset: 0x001ACEE4
	public void OnDisable()
	{
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
	}

	// Token: 0x06005383 RID: 21379 RVA: 0x001AECFC File Offset: 0x001ACEFC
	public void OnContinue()
	{
		if (!this.redeemerWidget.IsDone)
		{
			return;
		}
		StoryQuestLineRewardsModalModel storyQuestLineRewardsModalModel = this._model as StoryQuestLineRewardsModalModel;
		List<RedeemerItem> redeemers = storyQuestLineRewardsModalModel.redeemers;
		if (redeemers != null && redeemers.Count > 0 && CharacterManager.HasBeenCreated && CharacterManager.Instance.CurrentCharacter != null)
		{
			bool flag = false;
			bool flag2 = false;
			int i = 0;
			int count = redeemers.Count;
			while (i < count)
			{
				RedeemerItem redeemer = redeemers[i];
				GearModel prizeGear = redeemer.GetPrizeGear();
				if (prizeGear != null)
				{
					if (prizeGear is SpiritModel && CharacterManager.Instance.CurrentCharacter.SpiritsRecord.MarkSpiritAsSeen(prizeGear as SpiritModel))
					{
						flag = true;
					}
					else if (prizeGear is ItemModel && CharacterManager.Instance.CurrentCharacter.EquipmentRecord.MarkItemAsSeen(prizeGear as ItemModel))
					{
						flag2 = true;
					}
				}
				i++;
			}
			if (flag)
			{
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.Update(null, false);
			}
			if (flag2)
			{
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.Update(null, false);
			}
		}
		if (this.ContinueEvent != null)
		{
			this.ContinueEvent();
		}
		base.Close();
	}

	// Token: 0x06005384 RID: 21380 RVA: 0x001AEE50 File Offset: 0x001AD050
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		base.Close();
	}

	// Token: 0x04005809 RID: 22537
	public UISuccessDialogueRedeemerWidget redeemerWidget;

	// Token: 0x0400580A RID: 22538
	public UILabel instructions;

	// Token: 0x0400580B RID: 22539
	public UILabel prizeDescription;
}
