using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008DD RID: 2269
	[Tooltip("Interpolates between 2 Vector3 values over a specified Time.")]
	[ActionCategory(ActionCategory.Vector3)]
	public class Vector3Interpolate : FsmStateAction
	{
		// Token: 0x06003A47 RID: 14919 RVA: 0x000F504C File Offset: 0x000F324C
		public override void Reset()
		{
			this.mode = InterpolationType.Linear;
			this.fromVector = new FsmVector3
			{
				UseVariable = true
			};
			this.toVector = new FsmVector3
			{
				UseVariable = true
			};
			this.time = 1f;
			this.storeResult = null;
			this.finishEvent = null;
			this.realTime = false;
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x000F50B0 File Offset: 0x000F32B0
		public override void OnEnter()
		{
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.currentTime = 0f;
			if (this.storeResult == null)
			{
				base.Finish();
			}
			else
			{
				this.storeResult.Value = this.fromVector.Value;
			}
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x000F5100 File Offset: 0x000F3300
		public override void OnUpdate()
		{
			if (this.realTime)
			{
				this.currentTime = FsmTime.RealtimeSinceStartup - this.startTime;
			}
			else
			{
				this.currentTime += Time.deltaTime;
			}
			float num = this.currentTime / this.time.Value;
			InterpolationType interpolationType = this.mode;
			if (interpolationType != InterpolationType.Linear)
			{
				if (interpolationType == InterpolationType.EaseInOut)
				{
					num = Mathf.SmoothStep(0f, 1f, num);
				}
			}
			this.storeResult.Value = Vector3.Lerp(this.fromVector.Value, this.toVector.Value, num);
			if (num > 1f)
			{
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
				base.Finish();
			}
		}

		// Token: 0x040028D6 RID: 10454
		public InterpolationType mode;

		// Token: 0x040028D7 RID: 10455
		[RequiredField]
		public FsmVector3 fromVector;

		// Token: 0x040028D8 RID: 10456
		[RequiredField]
		public FsmVector3 toVector;

		// Token: 0x040028D9 RID: 10457
		[RequiredField]
		public FsmFloat time;

		// Token: 0x040028DA RID: 10458
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeResult;

		// Token: 0x040028DB RID: 10459
		public FsmEvent finishEvent;

		// Token: 0x040028DC RID: 10460
		[Tooltip("Ignore TimeScale")]
		public bool realTime;

		// Token: 0x040028DD RID: 10461
		private float startTime;

		// Token: 0x040028DE RID: 10462
		private float currentTime;
	}
}
