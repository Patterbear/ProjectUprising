using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A6A RID: 2666
public class SpiritMissionManageSpiritOverlayUIComponent : MonoBehaviour
{
	// Token: 0x060051E1 RID: 20961 RVA: 0x001A5A80 File Offset: 0x001A3C80
	public void SetMission(FusionMission mission)
	{
		this._mission = mission;
		if (!this._isTimerStarted)
		{
			base.StartCoroutine(this.UpdateTimeCoroutine());
		}
		this._isCompleted = false;
	}

	// Token: 0x060051E2 RID: 20962 RVA: 0x001A5AB4 File Offset: 0x001A3CB4
	protected void UpdateTime()
	{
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
			this.timerLabel.text = "ID_UI_SPIRITMISSIONS_COMPLETE";
		}
	}

	// Token: 0x060051E3 RID: 20963 RVA: 0x001A5B6C File Offset: 0x001A3D6C
	private IEnumerator UpdateTimeCoroutine()
	{
		this._isTimerStarted = true;
		for (;;)
		{
			this.UpdateTime();
			WaitForSeconds wait = new WaitForSeconds(1f);
			yield return wait;
		}
		yield break;
	}

	// Token: 0x04005669 RID: 22121
	public UILabel timerLabel;

	// Token: 0x0400566A RID: 22122
	private FusionMission _mission;

	// Token: 0x0400566B RID: 22123
	private bool _isTimerStarted;

	// Token: 0x0400566C RID: 22124
	private bool _isCompleted;
}
