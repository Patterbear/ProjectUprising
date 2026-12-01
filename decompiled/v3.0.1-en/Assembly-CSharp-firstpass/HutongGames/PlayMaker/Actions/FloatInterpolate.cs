using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000757 RID: 1879
	[Tooltip("Interpolates between 2 Float values over a specified Time.")]
	[ActionCategory(ActionCategory.Math)]
	public class FloatInterpolate : FsmStateAction
	{
		// Token: 0x060033F7 RID: 13303 RVA: 0x000DF704 File Offset: 0x000DD904
		public override void Reset()
		{
			this.mode = InterpolationType.Linear;
			this.fromFloat = null;
			this.toFloat = null;
			this.time = 1f;
			this.storeResult = null;
			this.finishEvent = null;
			this.realTime = false;
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x000DF74C File Offset: 0x000DD94C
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
				this.storeResult.Value = this.fromFloat.Value;
			}
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x000DF79C File Offset: 0x000DD99C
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
					this.storeResult.Value = Mathf.SmoothStep(this.fromFloat.Value, this.toFloat.Value, num);
				}
			}
			else
			{
				this.storeResult.Value = Mathf.Lerp(this.fromFloat.Value, this.toFloat.Value, num);
			}
			if (num > 1f)
			{
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
				base.Finish();
			}
		}

		// Token: 0x0400220E RID: 8718
		[Tooltip("Interpolation mode: Linear or EaseInOut.")]
		public InterpolationType mode;

		// Token: 0x0400220F RID: 8719
		[RequiredField]
		[Tooltip("Interpolate from this value.")]
		public FsmFloat fromFloat;

		// Token: 0x04002210 RID: 8720
		[Tooltip("Interpolate to this value.")]
		[RequiredField]
		public FsmFloat toFloat;

		// Token: 0x04002211 RID: 8721
		[Tooltip("Interpolate over this amount of time in seconds.")]
		[RequiredField]
		public FsmFloat time;

		// Token: 0x04002212 RID: 8722
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the current value in a float variable.")]
		[RequiredField]
		public FsmFloat storeResult;

		// Token: 0x04002213 RID: 8723
		[Tooltip("Event to send when the interpolation is finished.")]
		public FsmEvent finishEvent;

		// Token: 0x04002214 RID: 8724
		[Tooltip("Ignore TimeScale. Useful if the game is paused (Time scaled to 0).")]
		public bool realTime;

		// Token: 0x04002215 RID: 8725
		private float startTime;

		// Token: 0x04002216 RID: 8726
		private float currentTime;
	}
}
