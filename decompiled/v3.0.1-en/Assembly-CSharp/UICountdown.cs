using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000B12 RID: 2834
public class UICountdown : MonoBehaviour
{
	// Token: 0x060056CD RID: 22221 RVA: 0x001BF57C File Offset: 0x001BD77C
	public void SetExpiration(string header, int expiresAt, string expired = "ID_UI_EXPIRED")
	{
		this._header = ((!(header != string.Empty)) ? header : GlobalStringData.GetLocalizedString(header, true));
		this._header = string.Format("{0} ", this._header);
		this._expired = ((!(expired != string.Empty)) ? expired : GlobalStringData.GetLocalizedString(expired, true));
		this._expiresAt = expiresAt;
		if (base.gameObject.activeInHierarchy)
		{
			base.StopAllCoroutines();
			base.StartCoroutine(this.UpdateTimeCoroutine());
		}
	}

	// Token: 0x060056CE RID: 22222 RVA: 0x001BF610 File Offset: 0x001BD810
	private void OnEnable()
	{
		base.StopAllCoroutines();
		base.StartCoroutine(this.UpdateTimeCoroutine());
	}

	// Token: 0x060056CF RID: 22223 RVA: 0x001BF628 File Offset: 0x001BD828
	protected virtual void UpdateTime()
	{
		if (EB.Time.Now < this._expiresAt)
		{
			this.label.LiteralText = UICountdown.GetCountdownString(this._expiresAt, this._header);
		}
		else
		{
			if (!this._hasFiredExpiredEvent && this.onExpired != null)
			{
				this.onExpired();
				this._hasFiredExpiredEvent = true;
			}
			this.label.LiteralText = this._expired;
		}
	}

	// Token: 0x060056D0 RID: 22224 RVA: 0x001BF6A0 File Offset: 0x001BD8A0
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

	// Token: 0x060056D1 RID: 22225 RVA: 0x001BF6BC File Offset: 0x001BD8BC
	public static string GetCountdownString(int time, string header)
	{
		return header + Localizer.FormatTime(time - EB.Time.Now, true, true);
	}

	// Token: 0x04005B89 RID: 23433
	public UILabel label;

	// Token: 0x04005B8A RID: 23434
	public System.Action onExpired;

	// Token: 0x04005B8B RID: 23435
	private int _expiresAt;

	// Token: 0x04005B8C RID: 23436
	private string _header;

	// Token: 0x04005B8D RID: 23437
	private string _expired;

	// Token: 0x04005B8E RID: 23438
	private bool _hasFiredExpiredEvent;
}
