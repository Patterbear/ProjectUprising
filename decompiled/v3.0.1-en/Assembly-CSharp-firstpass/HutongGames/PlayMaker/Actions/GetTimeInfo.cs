using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E0 RID: 2016
	[ActionCategory(ActionCategory.Time)]
	[Tooltip("Gets various useful Time measurements.")]
	public class GetTimeInfo : FsmStateAction
	{
		// Token: 0x0600360E RID: 13838 RVA: 0x000E65B0 File Offset: 0x000E47B0
		public override void Reset()
		{
			this.getInfo = GetTimeInfo.TimeInfo.TimeSinceLevelLoad;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x000E65C8 File Offset: 0x000E47C8
		public override void OnEnter()
		{
			this.DoGetTimeInfo();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x000E65E4 File Offset: 0x000E47E4
		public override void OnUpdate()
		{
			this.DoGetTimeInfo();
		}

		// Token: 0x06003611 RID: 13841 RVA: 0x000E65EC File Offset: 0x000E47EC
		private void DoGetTimeInfo()
		{
			switch (this.getInfo)
			{
			case GetTimeInfo.TimeInfo.DeltaTime:
				this.storeValue.Value = Time.deltaTime;
				break;
			case GetTimeInfo.TimeInfo.TimeScale:
				this.storeValue.Value = Time.timeScale;
				break;
			case GetTimeInfo.TimeInfo.SmoothDeltaTime:
				this.storeValue.Value = Time.smoothDeltaTime;
				break;
			case GetTimeInfo.TimeInfo.TimeInCurrentState:
				this.storeValue.Value = base.State.StateTime;
				break;
			case GetTimeInfo.TimeInfo.TimeSinceStartup:
				this.storeValue.Value = Time.time;
				break;
			case GetTimeInfo.TimeInfo.TimeSinceLevelLoad:
				this.storeValue.Value = Time.timeSinceLevelLoad;
				break;
			case GetTimeInfo.TimeInfo.RealTimeSinceStartup:
				this.storeValue.Value = FsmTime.RealtimeSinceStartup;
				break;
			case GetTimeInfo.TimeInfo.RealTimeInCurrentState:
				this.storeValue.Value = FsmTime.RealtimeSinceStartup - base.State.RealStartTime;
				break;
			default:
				this.storeValue.Value = 0f;
				break;
			}
		}

		// Token: 0x0400246A RID: 9322
		public GetTimeInfo.TimeInfo getInfo;

		// Token: 0x0400246B RID: 9323
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeValue;

		// Token: 0x0400246C RID: 9324
		public bool everyFrame;

		// Token: 0x020007E1 RID: 2017
		public enum TimeInfo
		{
			// Token: 0x0400246E RID: 9326
			DeltaTime,
			// Token: 0x0400246F RID: 9327
			TimeScale,
			// Token: 0x04002470 RID: 9328
			SmoothDeltaTime,
			// Token: 0x04002471 RID: 9329
			TimeInCurrentState,
			// Token: 0x04002472 RID: 9330
			TimeSinceStartup,
			// Token: 0x04002473 RID: 9331
			TimeSinceLevelLoad,
			// Token: 0x04002474 RID: 9332
			RealTimeSinceStartup,
			// Token: 0x04002475 RID: 9333
			RealTimeInCurrentState
		}
	}
}
