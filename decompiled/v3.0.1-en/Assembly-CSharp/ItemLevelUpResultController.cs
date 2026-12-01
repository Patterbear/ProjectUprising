using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000766 RID: 1894
public class ItemLevelUpResultController : FusionScreenUI
{
	// Token: 0x0600377B RID: 14203 RVA: 0x00139060 File Offset: 0x00137260
	public void StartAnimation(ItemInstance newItem, ItemInstance oldItem, Action onClose = null)
	{
		this._onClose = (Action)Delegate.Combine(this._onClose, onClose);
		this._interrupt = false;
		this.inputBlocker.enabled = true;
		base.StartCoroutine(this.AnimationCoroutine(newItem, oldItem));
	}

	// Token: 0x0600377C RID: 14204 RVA: 0x0013909C File Offset: 0x0013729C
	private IEnumerator AnimationCoroutine(ItemInstance newItem, ItemInstance oldItem)
	{
		this.beforeStats.SetItem(oldItem, false, null);
		this.afterStats.SetItem(newItem, true, oldItem);
		float speedUpRate = (float)Math.Ceiling((double)(newItem.PowerUpLevel - oldItem.PowerUpLevel) / 10.0);
		speedUpRate = Mathf.Clamp(speedUpRate, 0.1f, 10f);
		this.xpBar.SetItem(oldItem);
		this._soundLooping = true;
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PowerUpResults_Countdown, true);
		ItemInstance lastItem = oldItem;
		int i = oldItem.PowerUpLevel + 1;
		while (i <= newItem.PowerUpLevel + 1 && !this._interrupt)
		{
			bool isLastLevel = i == newItem.PowerUpLevel + 1;
			ItemInstance nextItem;
			if (isLastLevel)
			{
				nextItem = newItem;
			}
			else
			{
				nextItem = new ItemInstance(newItem.ItemId, newItem.Rarity, newItem.AffixIds);
				nextItem.XP = newItem.Model.xpCurve.XPForLevel(i);
				nextItem.PowerUpLevel = i;
			}
			yield return base.StartCoroutine(this.xpBar.AnimateBar(nextItem, lastItem, speedUpRate));
			this.afterStats.UpdateStats(nextItem, true, oldItem);
			this.xpBar.SetItem(nextItem);
			if (nextItem.PowerUpLevel > lastItem.PowerUpLevel)
			{
				FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_LevelUp_Fill, true);
				this.xpBar.Pulse();
				this.afterStats.PulseStats();
			}
			lastItem = nextItem;
			i++;
		}
		if (this._interrupt)
		{
			this.afterStats.UpdateStats(newItem, true, oldItem);
			this.xpBar.SetItem(newItem);
		}
		this.inputBlocker.enabled = false;
		this.StopLoopingSound();
		yield break;
	}

	// Token: 0x0600377D RID: 14205 RVA: 0x001390D4 File Offset: 0x001372D4
	public void OnContinueClick()
	{
		base.Close();
	}

	// Token: 0x0600377E RID: 14206 RVA: 0x001390DC File Offset: 0x001372DC
	public void OnCloseClick()
	{
		base.Close();
	}

	// Token: 0x0600377F RID: 14207 RVA: 0x001390E4 File Offset: 0x001372E4
	public override IEnumerator OnClosed()
	{
		this.StopLoopingSound();
		if (this._onClose != null)
		{
			this._onClose();
		}
		yield return base.StartCoroutine(base.OnClosed());
		yield break;
	}

	// Token: 0x06003780 RID: 14208 RVA: 0x00139100 File Offset: 0x00137300
	private void StopLoopingSound()
	{
		if (this._soundLooping)
		{
			this._soundLooping = false;
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_PowerUpResults_Countdown, false);
		}
	}

	// Token: 0x06003781 RID: 14209 RVA: 0x00139120 File Offset: 0x00137320
	private void Update()
	{
		if (this._interrupt)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < Input.touchCount; i++)
		{
			if (Input.touches[i].phase == TouchPhase.Began)
			{
				flag = true;
				break;
			}
		}
		flag = (flag || Input.GetMouseButtonDown(0));
		if (flag)
		{
			this.xpBar.InterruptAnimation();
			this._interrupt = true;
		}
	}

	// Token: 0x06003782 RID: 14210 RVA: 0x00139198 File Offset: 0x00137398
	public override bool TakeBackButtonAction()
	{
		if (!this._interrupt)
		{
			this.xpBar.InterruptAnimation();
			this._interrupt = true;
			return true;
		}
		return base.TakeBackButtonAction();
	}

	// Token: 0x0400404C RID: 16460
	public Collider inputBlocker;

	// Token: 0x0400404D RID: 16461
	public UIItemStats beforeStats;

	// Token: 0x0400404E RID: 16462
	public UIItemStats afterStats;

	// Token: 0x0400404F RID: 16463
	public UIItemXPBar xpBar;

	// Token: 0x04004050 RID: 16464
	private Action _onClose;

	// Token: 0x04004051 RID: 16465
	private bool _soundLooping;

	// Token: 0x04004052 RID: 16466
	private bool _interrupt;
}
