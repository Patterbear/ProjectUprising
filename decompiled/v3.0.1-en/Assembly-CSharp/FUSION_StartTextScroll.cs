using System;
using HutongGames.PlayMaker;

// Token: 0x020006BB RID: 1723
[ActionCategory("Fusion")]
public class FUSION_StartTextScroll : FsmStateAction
{
	// Token: 0x0600345E RID: 13406 RVA: 0x00128274 File Offset: 0x00126474
	public override void OnEnter()
	{
		bool flag = false;
		if (ScrollingTextHUDLogic.Instance())
		{
			flag = ScrollingTextHUDLogic.Instance().StartScroll(this.textKey, this.textScrollTime, new ScrollingTextHUDLogic.ScrollEndDelegate(this.OnScrollEnd));
			this._perCentCompleteTracker = ScrollingTextHUDLogic.Instance().CalculateCompletionPerCent();
		}
		if (!flag || FsmEvent.IsNullOrEmpty(this.callOnEndPerCent))
		{
			base.Finish();
		}
	}

	// Token: 0x0600345F RID: 13407 RVA: 0x001282E4 File Offset: 0x001264E4
	public override void OnUpdate()
	{
		if (!FsmEvent.IsNullOrEmpty(this.callOnEndPerCent) && !this._hasEndCallbackBeenCalled)
		{
			if (!ScrollingTextHUDLogic.Instance().IsActive() || ScrollingTextHUDLogic.Instance().CalculateCompletionPerCent() < this._perCentCompleteTracker)
			{
				base.Finish();
			}
			else
			{
				this._perCentCompleteTracker = ScrollingTextHUDLogic.Instance().CalculateCompletionPerCent();
				if (ScrollingTextHUDLogic.Instance().CalculateCompletionPerCent() > this.endPerCent)
				{
					base.Fsm.Event(this.callOnEndPerCent);
					this._hasEndCallbackBeenCalled = true;
					base.Finish();
				}
			}
		}
	}

	// Token: 0x06003460 RID: 13408 RVA: 0x00128380 File Offset: 0x00126580
	public void OnScrollEnd(float completion)
	{
		float num = completion * 100f;
		if (!FsmEvent.IsNullOrEmpty(this.callOnEndPerCent) && !this._hasEndCallbackBeenCalled && num >= this.endPerCent)
		{
			base.Fsm.Event(this.callOnEndPerCent);
			this._hasEndCallbackBeenCalled = true;
		}
		base.Finish();
	}

	// Token: 0x04003C6F RID: 15471
	public string textKey = string.Empty;

	// Token: 0x04003C70 RID: 15472
	public float textScrollTime = 20f;

	// Token: 0x04003C71 RID: 15473
	public FsmEvent callOnEndPerCent;

	// Token: 0x04003C72 RID: 15474
	public float endPerCent;

	// Token: 0x04003C73 RID: 15475
	private bool _hasEndCallbackBeenCalled;

	// Token: 0x04003C74 RID: 15476
	private float _perCentCompleteTracker;
}
