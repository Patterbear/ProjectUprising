using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008E8 RID: 2280
	[ActionCategory(ActionCategory.Time)]
	[Tooltip("Delays a State from finishing by the specified time. NOTE: Other actions continue, but FINISHED can't happen before Time.")]
	public class Wait : FsmStateAction
	{
		// Token: 0x06003A70 RID: 14960 RVA: 0x000F5A14 File Offset: 0x000F3C14
		public override void Reset()
		{
			this.time = 1f;
			this.finishEvent = null;
			this.realTime = false;
		}

		// Token: 0x06003A71 RID: 14961 RVA: 0x000F5A34 File Offset: 0x000F3C34
		public override void OnEnter()
		{
			if (this.time.Value <= 0f)
			{
				base.Fsm.Event(this.finishEvent);
				base.Finish();
				return;
			}
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.timer = 0f;
		}

		// Token: 0x06003A72 RID: 14962 RVA: 0x000F5A84 File Offset: 0x000F3C84
		public override void OnUpdate()
		{
			if (this.realTime)
			{
				this.timer = FsmTime.RealtimeSinceStartup - this.startTime;
			}
			else
			{
				this.timer += Time.deltaTime;
			}
			if (this.timer >= this.time.Value)
			{
				base.Finish();
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
			}
		}

		// Token: 0x0400290A RID: 10506
		[RequiredField]
		public FsmFloat time;

		// Token: 0x0400290B RID: 10507
		public FsmEvent finishEvent;

		// Token: 0x0400290C RID: 10508
		public bool realTime;

		// Token: 0x0400290D RID: 10509
		private float startTime;

		// Token: 0x0400290E RID: 10510
		private float timer;
	}
}
