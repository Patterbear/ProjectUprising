using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020008E5 RID: 2277
public class UISpiritStatus : MonoBehaviour
{
	// Token: 0x17000AEC RID: 2796
	// (get) Token: 0x06004407 RID: 17415 RVA: 0x00163F6C File Offset: 0x0016216C
	// (set) Token: 0x06004408 RID: 17416 RVA: 0x00163F74 File Offset: 0x00162174
	public SpiritInstance Spirit
	{
		get
		{
			return this.spirit;
		}
		set
		{
			this.spirit = value;
			this.CheckState();
			this.Render();
		}
	}

	// Token: 0x17000AED RID: 2797
	// (get) Token: 0x06004409 RID: 17417 RVA: 0x00163F8C File Offset: 0x0016218C
	private FusionMission Mission
	{
		get
		{
			return (this.spirit != null) ? this.spirit.GetCurrentMission() : null;
		}
	}

	// Token: 0x0600440A RID: 17418 RVA: 0x00163FAC File Offset: 0x001621AC
	private void CheckState()
	{
		if (this.Mission != null && !this.Mission.IsCompleted)
		{
			this.StartTimer();
		}
		else
		{
			this.StopTimer();
		}
	}

	// Token: 0x0600440B RID: 17419 RVA: 0x00163FE8 File Offset: 0x001621E8
	private void Render()
	{
		string spriteName = "SWK_Icon_CrewRun";
		string text = "ID_UI_SPIRIT_STATUS_AVAILABLE";
		Color color = this.availableColor;
		if (this.Mission != null)
		{
			text = "ID_UI_SPIRIT_STATUS_" + ((!this.Mission.IsCompleted) ? "INPROGRESS" : "COMPLETED");
			color = ((!this.Mission.IsCompleted) ? this.inProgressColor : this.completedColor);
			spriteName = "SWK_Icon_CrewRunActive";
		}
		this.statusIcon.color = color;
		this.statusIcon.spriteName = spriteName;
		if (this.Mission != null && !this.Mission.IsCompleted)
		{
			TimeSpan timeSpan = new TimeSpan(0, 0, this.Mission.CompletedAt - EB.Time.Now);
			this.statusLabel.SetFormattedText(text, new object[]
			{
				((int)timeSpan.TotalHours).ToString("00"),
				timeSpan.Minutes.ToString("00"),
				timeSpan.Seconds.ToString("00")
			});
		}
		else
		{
			this.statusLabel.text = text;
		}
	}

	// Token: 0x0600440C RID: 17420 RVA: 0x00164120 File Offset: 0x00162320
	private void OnEnable()
	{
		if (this.queuedTimer)
		{
			this.queuedTimer = false;
			this.CheckState();
		}
	}

	// Token: 0x0600440D RID: 17421 RVA: 0x0016413C File Offset: 0x0016233C
	private void OnDestroy()
	{
		this.StopTimer();
	}

	// Token: 0x0600440E RID: 17422 RVA: 0x00164144 File Offset: 0x00162344
	private IEnumerator Tick()
	{
		yield return new WaitForSeconds(1f);
		this.Render();
		if (this.Mission != null && !this.Mission.IsCompleted)
		{
			base.StartCoroutine(this.Tick());
		}
		else
		{
			this.StopTimer();
		}
		yield break;
	}

	// Token: 0x0600440F RID: 17423 RVA: 0x00164160 File Offset: 0x00162360
	private void StopTimer()
	{
		if (!this.isTicking)
		{
			return;
		}
		base.StopCoroutine(this.Tick());
		this.isTicking = false;
	}

	// Token: 0x06004410 RID: 17424 RVA: 0x00164184 File Offset: 0x00162384
	private void StartTimer()
	{
		if (this.isTicking || !base.isActiveAndEnabled)
		{
			this.queuedTimer = !base.isActiveAndEnabled;
			return;
		}
		base.StartCoroutine(this.Tick());
		this.isTicking = true;
	}

	// Token: 0x04004A25 RID: 18981
	public UISprite statusIcon;

	// Token: 0x04004A26 RID: 18982
	public UILabel statusLabel;

	// Token: 0x04004A27 RID: 18983
	public Color availableColor;

	// Token: 0x04004A28 RID: 18984
	public Color inProgressColor;

	// Token: 0x04004A29 RID: 18985
	public Color completedColor;

	// Token: 0x04004A2A RID: 18986
	private bool isTicking;

	// Token: 0x04004A2B RID: 18987
	private bool queuedTimer;

	// Token: 0x04004A2C RID: 18988
	private SpiritInstance spirit;
}
