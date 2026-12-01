using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A6D RID: 2669
public class SpiritMissionSpiritOverlayUIComponent : MonoBehaviour
{
	// Token: 0x060051F4 RID: 20980 RVA: 0x001A5DAC File Offset: 0x001A3FAC
	public void SetMission(FusionMission mission)
	{
		this._mission = mission;
		TimeSpan timeSpan = new TimeSpan(0, 0, this._mission.CompletedAt - EB.Time.Now);
		if (timeSpan.TotalSeconds > 0.0)
		{
			this.timerLabel.gameObject.SetActive(true);
			this.inProgressIcon.SetActive(true);
			this.completeIcon.SetActive(false);
			this._isCompleted = false;
		}
		else
		{
			this.timerLabel.gameObject.SetActive(false);
			this.inProgressIcon.SetActive(false);
			this.completeIcon.SetActive(true);
			this._isCompleted = true;
		}
	}

	// Token: 0x060051F5 RID: 20981 RVA: 0x001A5E54 File Offset: 0x001A4054
	public void OnEnable()
	{
		base.StartCoroutine(this.UpdateTimeCoroutine());
	}

	// Token: 0x060051F6 RID: 20982 RVA: 0x001A5E64 File Offset: 0x001A4064
	public void Start()
	{
		this.UpdateTime();
	}

	// Token: 0x060051F7 RID: 20983 RVA: 0x001A5E6C File Offset: 0x001A406C
	protected void UpdateTime()
	{
		if (this._mission == null)
		{
			return;
		}
		TimeSpan timeSpan = new TimeSpan(0, 0, this._mission.CompletedAt - EB.Time.Now);
		if (timeSpan.TotalSeconds > 0.0)
		{
			this.timerLabel.SetFormattedText("ID_UI_SPIRITMISSIONS_TIME", new object[]
			{
				((int)timeSpan.TotalHours).ToString("00"),
				timeSpan.Minutes.ToString("00"),
				timeSpan.Seconds.ToString("00")
			});
		}
		else if (!this._isCompleted)
		{
			this.timerLabel.gameObject.SetActive(false);
			this.inProgressIcon.SetActive(false);
			this.completeIcon.SetActive(true);
			this._isCompleted = true;
		}
	}

	// Token: 0x060051F8 RID: 20984 RVA: 0x001A5F50 File Offset: 0x001A4150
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

	// Token: 0x04005670 RID: 22128
	public UILabel timerLabel;

	// Token: 0x04005671 RID: 22129
	public GameObject inProgressIcon;

	// Token: 0x04005672 RID: 22130
	public GameObject completeIcon;

	// Token: 0x04005673 RID: 22131
	private FusionMission _mission;

	// Token: 0x04005674 RID: 22132
	private bool _isCompleted;
}
