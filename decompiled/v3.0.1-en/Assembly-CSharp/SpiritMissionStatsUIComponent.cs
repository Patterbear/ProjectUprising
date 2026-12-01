using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A6E RID: 2670
public class SpiritMissionStatsUIComponent : MonoBehaviour
{
	// Token: 0x060051FA RID: 20986 RVA: 0x001A5F74 File Offset: 0x001A4174
	public virtual void SetMission(FusionMission mission)
	{
		this._mission = mission;
		this.nameLabel.LiteralText = this._mission.DisplayName;
		if (this.descriptionLabel != null)
		{
			this.descriptionLabel.LiteralText = this._mission.Description;
		}
		TimeSpan timeSpan = new TimeSpan(0, 0, this._mission.Duration);
		this.durationLabel.SetFormattedText("ID_UI_SPIRITMISSIONS_TIME", new object[]
		{
			((int)timeSpan.TotalHours).ToString("00"),
			timeSpan.Minutes.ToString("00"),
			timeSpan.Seconds.ToString("00")
		});
		if (this.spiritCountLabel != null)
		{
			this.spiritCountLabel.LiteralText = this._mission.NumberSpiritsRequired.ToString();
		}
		if (this.levelLabel != null)
		{
			this.levelLabel.LiteralText = this._mission.TargetLevel.ToString();
		}
		if (this.typeLabel != null)
		{
			this.typeLabel.text = mission.Type.GetMissionTypeLabel();
		}
		if (this.starsLabel != null)
		{
			this.starsLabel.LiteralText = this._mission.TargetRarity.ToString();
		}
		this.rewardIcon.LoadMainTexture(mission.DisplayImage);
		if (this.rareMissionBorder != null && mission.Rare)
		{
			this.rareMissionBorder.SetActive(true);
		}
		base.StartCoroutine(this.UpdateTimeCoroutine());
	}

	// Token: 0x060051FB RID: 20987 RVA: 0x001A6134 File Offset: 0x001A4334
	protected virtual void UpdateTime()
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, this._mission.ExpiredAt - EB.Time.Now);
		this.endsInLabel.SetFormattedText("ID_UI_SPIRITMISSIONS_ENDSIN", new object[]
		{
			((int)timeSpan.TotalHours).ToString("00"),
			timeSpan.Minutes.ToString("00"),
			timeSpan.Seconds.ToString("00")
		});
	}

	// Token: 0x060051FC RID: 20988 RVA: 0x001A61B8 File Offset: 0x001A43B8
	private IEnumerator UpdateTimeCoroutine()
	{
		for (;;)
		{
			this.UpdateTime();
			WaitForSeconds wait = new WaitForSeconds(1f);
			yield return wait;
		}
		yield break;
	}

	// Token: 0x04005675 RID: 22133
	public UILabel nameLabel;

	// Token: 0x04005676 RID: 22134
	public UILabel typeLabel;

	// Token: 0x04005677 RID: 22135
	public UILabel descriptionLabel;

	// Token: 0x04005678 RID: 22136
	public UILabel spiritCountLabel;

	// Token: 0x04005679 RID: 22137
	public UILabel levelLabel;

	// Token: 0x0400567A RID: 22138
	public UILabel starsLabel;

	// Token: 0x0400567B RID: 22139
	public UILabel durationLabel;

	// Token: 0x0400567C RID: 22140
	public UILabel endsInLabel;

	// Token: 0x0400567D RID: 22141
	public UITextureAsync rewardIcon;

	// Token: 0x0400567E RID: 22142
	public GameObject rareMissionBorder;

	// Token: 0x0400567F RID: 22143
	protected FusionMission _mission;
}
