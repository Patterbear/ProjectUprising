using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000A0D RID: 2573
public class MOTDScreen : FusionScreenUI
{
	// Token: 0x140000D6 RID: 214
	// (add) Token: 0x06004E75 RID: 20085 RVA: 0x00193688 File Offset: 0x00191888
	// (remove) Token: 0x06004E76 RID: 20086 RVA: 0x001936A0 File Offset: 0x001918A0
	public static event Action ClosedEvent;

	// Token: 0x17000CC7 RID: 3271
	// (get) Token: 0x06004E77 RID: 20087 RVA: 0x001936B8 File Offset: 0x001918B8
	// (set) Token: 0x06004E78 RID: 20088 RVA: 0x001936C0 File Offset: 0x001918C0
	public bool ShowWhenDoneLoading { get; set; }

	// Token: 0x17000CC8 RID: 3272
	// (get) Token: 0x06004E79 RID: 20089 RVA: 0x001936CC File Offset: 0x001918CC
	public override bool AutoOpenWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000CC9 RID: 3273
	// (get) Token: 0x06004E7A RID: 20090 RVA: 0x001936D0 File Offset: 0x001918D0
	public override bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004E7B RID: 20091 RVA: 0x001936D4 File Offset: 0x001918D4
	private void Awake()
	{
		if (this.panel != null)
		{
			MOTDPanel motdpanel = this.panel;
			motdpanel.DoneLoading = (Action)Delegate.Combine(motdpanel.DoneLoading, new Action(this.OnDoneLoading));
		}
	}

	// Token: 0x06004E7C RID: 20092 RVA: 0x0019371C File Offset: 0x0019191C
	public override Coroutine OpenWithCoroutine()
	{
		Coroutine result = base.OpenWithCoroutine();
		if (this.panel != null)
		{
			this.panel.newsScrollViewPanel.GetComponent<UIScrollView>().centerOnChild = this.panel.newsTable.GetComponent<UICenterOnChild>();
		}
		return result;
	}

	// Token: 0x06004E7D RID: 20093 RVA: 0x00193768 File Offset: 0x00191968
	public override IEnumerator OnOpened()
	{
		this._ts = UITweener.Begin<TweenScale>(base.gameObject, 0.2f);
		this._ts.from = 0.5f * Vector3.one;
		this._ts.to = Vector3.one;
		return base.OnOpened();
	}

	// Token: 0x06004E7E RID: 20094 RVA: 0x001937BC File Offset: 0x001919BC
	public void OnDoneLoading()
	{
		MOTDPanel motdpanel = this.panel;
		motdpanel.DoneLoading = (Action)Delegate.Remove(motdpanel.DoneLoading, new Action(this.OnDoneLoading));
		base.Open();
	}

	// Token: 0x06004E7F RID: 20095 RVA: 0x001937EC File Offset: 0x001919EC
	public override IEnumerator OnClosed()
	{
		if (MOTDScreen.ClosedEvent != null)
		{
			MOTDScreen.ClosedEvent();
		}
		if (this._ts != null)
		{
			this._ts.tweenFactor = 1f;
			this._ts.PlayReverse();
			while (this._ts.tweenFactor > 0f)
			{
				yield return null;
			}
		}
		yield return base.StartCoroutine(base.OnClosed());
		yield break;
	}

	// Token: 0x06004E80 RID: 20096 RVA: 0x00193808 File Offset: 0x00191A08
	public override bool TakeBackButtonAction()
	{
		if (base.AllowBackButtonAndClose)
		{
			base.Close();
			return true;
		}
		return false;
	}

	// Token: 0x040052C5 RID: 21189
	public MOTDPanel panel;

	// Token: 0x040052C6 RID: 21190
	private TweenScale _ts;
}
