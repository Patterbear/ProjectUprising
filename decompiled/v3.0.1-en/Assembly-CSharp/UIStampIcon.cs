using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A09 RID: 2569
public class UIStampIcon : MonoBehaviour
{
	// Token: 0x17000CC5 RID: 3269
	// (get) Token: 0x06004E55 RID: 20053 RVA: 0x001928E8 File Offset: 0x00190AE8
	public List<RedeemerItem> Prizes
	{
		get
		{
			return this.tile.prizes;
		}
	}

	// Token: 0x06004E56 RID: 20054 RVA: 0x001928F8 File Offset: 0x00190AF8
	public void SetData(SparxFusionLoginRewardTileData tile, UIStampIcon.eStampType type, bool claimed, int columns)
	{
		this.tile = tile;
		this.type = type;
		this.dayLabel.LiteralText = (tile.y * columns + tile.x + 1).ToString();
		List<RedeemerItem> redeemers = tile.prizes.ProcessForUIDisplay(true);
		if (tile.type == SparxFusionLoginRewardTileData.TileType.Prize)
		{
			this.rewardIcon.SetSprite(string.Empty, null);
			RedeemerItem redeemerItem = redeemers.FindMostImportantRedeemer();
			if (redeemerItem != null)
			{
				if (this._detailedRewardIcon != null)
				{
					this._detailedRewardIcon.SetRedeemer(redeemerItem, false);
				}
				else
				{
					this._detailedRewardIcon = RewardIcon.Create(base.gameObject, redeemerItem, false, false);
				}
				this._detailedRewardIcon.ChangeDisplayMode(eGearDisplayMode.CalendarReward);
			}
			else if (this._detailedRewardIcon != null)
			{
				UnityEngine.Object.Destroy(this._detailedRewardIcon.gameObject);
				this._detailedRewardIcon = null;
			}
		}
		else if (tile.type == SparxFusionLoginRewardTileData.TileType.Mystery)
		{
			if (this._detailedRewardIcon != null)
			{
				UnityEngine.Object.Destroy(this._detailedRewardIcon.gameObject);
				this._detailedRewardIcon = null;
			}
			this.rewardIcon.SetTexture("Bundles/UI/UI_Rewards/Icon_Reward_Mystery", string.Empty);
		}
		else if (tile.type == SparxFusionLoginRewardTileData.TileType.Empty)
		{
			if (this._detailedRewardIcon != null)
			{
				UnityEngine.Object.Destroy(this._detailedRewardIcon.gameObject);
				this._detailedRewardIcon = null;
			}
			this.rewardIcon.SetSprite(string.Empty, null);
		}
		this.SetClaimed(claimed);
	}

	// Token: 0x06004E57 RID: 20055 RVA: 0x00192A84 File Offset: 0x00190C84
	public void Reveal()
	{
		this.SetupRevealSprites();
		this.SetClaimed(true);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_DailyLogin_Stamp, true);
	}

	// Token: 0x06004E58 RID: 20056 RVA: 0x00192AA0 File Offset: 0x00190CA0
	public void SetupRevealSprites()
	{
		if (this.type == UIStampIcon.eStampType.Monthly)
		{
			if (this.stampIcon.GetComponent<TweenAlpha>() != null)
			{
				this.stampIcon.GetComponent<UISprite>().alpha = 0f;
				this.stampIcon.GetComponent<TweenAlpha>().enabled = true;
			}
			if (this.stampIcon.GetComponent<TweenScale>() != null)
			{
				this.stampIcon.transform.localScale = this.stampIcon.GetComponent<TweenScale>().from;
				this.stampIcon.GetComponent<TweenScale>().enabled = true;
			}
		}
		if (this.type == UIStampIcon.eStampType.Weekly)
		{
			if (this.checkmarkIcon.GetComponent<TweenAlpha>() != null)
			{
				this.checkmarkIcon.GetComponent<UISprite>().alpha = 0f;
				this.checkmarkIcon.GetComponent<TweenAlpha>().enabled = true;
			}
			if (this.checkmarkIcon.GetComponent<TweenScale>() != null)
			{
				this.checkmarkIcon.transform.localScale = this.checkmarkIcon.GetComponent<TweenScale>().from;
				this.checkmarkIcon.GetComponent<TweenScale>().enabled = true;
			}
		}
	}

	// Token: 0x06004E59 RID: 20057 RVA: 0x00192BCC File Offset: 0x00190DCC
	private void SetClaimed(bool isClaimed)
	{
		if (this._detailedRewardIcon != null)
		{
			this._detailedRewardIcon.GetComponent<UIWidget>().alpha = ((!isClaimed) ? 0.37f : 1f);
		}
		this.checkmarkIcon.SetActive(this.type == UIStampIcon.eStampType.Weekly && isClaimed);
		this.stampIcon.SetActive(this.type == UIStampIcon.eStampType.Monthly && isClaimed);
		this.dayLabel.alpha = ((!isClaimed) ? 0.3f : 1f);
		this.gearDarkBG.gameObject.SetActive(!isClaimed);
	}

	// Token: 0x04005296 RID: 21142
	public GameObject checkmarkIcon;

	// Token: 0x04005297 RID: 21143
	public GameObject stampIcon;

	// Token: 0x04005298 RID: 21144
	public FusionIcon rewardIcon;

	// Token: 0x04005299 RID: 21145
	private RewardIcon _detailedRewardIcon;

	// Token: 0x0400529A RID: 21146
	public UILabel dayLabel;

	// Token: 0x0400529B RID: 21147
	public UISprite gearDarkBG;

	// Token: 0x0400529C RID: 21148
	private SparxFusionLoginRewardTileData tile;

	// Token: 0x0400529D RID: 21149
	private UIStampIcon.eStampType type;

	// Token: 0x02000A0A RID: 2570
	public enum eStampType
	{
		// Token: 0x0400529F RID: 21151
		Weekly,
		// Token: 0x040052A0 RID: 21152
		Monthly
	}
}
