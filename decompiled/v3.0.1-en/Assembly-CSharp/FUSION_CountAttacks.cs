using System;
using HutongGames.PlayMaker;

// Token: 0x02000667 RID: 1639
[ActionCategory("Fusion AI")]
public class FUSION_CountAttacks : FsmStateAction
{
	// Token: 0x06003380 RID: 13184 RVA: 0x00124D3C File Offset: 0x00122F3C
	public override void OnEnter()
	{
		if (this.resetOnRestart.Value)
		{
			this._attackCount = 0;
		}
		EventManager.instance.AddListener<OnDamageEvent>(new EventManager.EventDelegate<OnDamageEvent>(this.OnDamage), 0);
	}

	// Token: 0x06003381 RID: 13185 RVA: 0x00124D78 File Offset: 0x00122F78
	private void OnDamage(OnDamageEvent evt)
	{
		if (evt.attacker == base.Owner)
		{
			this._attackCount++;
			if (this._attackCount == this.eventThreshold.Value)
			{
				base.Fsm.Event(this.callEvent);
				EventManager.instance.RemoveListener<OnDamageEvent>(new EventManager.EventDelegate<OnDamageEvent>(this.OnDamage));
				base.Finish();
			}
		}
	}

	// Token: 0x04003B77 RID: 15223
	public FsmInt eventThreshold;

	// Token: 0x04003B78 RID: 15224
	public FsmEvent callEvent;

	// Token: 0x04003B79 RID: 15225
	public FsmBool resetOnRestart;

	// Token: 0x04003B7A RID: 15226
	private int _attackCount;
}
