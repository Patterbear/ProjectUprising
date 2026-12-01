using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008C2 RID: 2242
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Starts location service updates. Last location coordinates can be retrieved with GetLocationInfo.")]
	public class StartLocationServiceUpdates : FsmStateAction
	{
		// Token: 0x060039D5 RID: 14805 RVA: 0x000F3508 File Offset: 0x000F1708
		public override void Reset()
		{
			this.maxWait = 20f;
			this.desiredAccuracy = 10f;
			this.updateDistance = 10f;
			this.successEvent = null;
			this.failedEvent = null;
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x000F3554 File Offset: 0x000F1754
		public override void OnEnter()
		{
			base.Finish();
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x000F355C File Offset: 0x000F175C
		public override void OnUpdate()
		{
		}

		// Token: 0x04002852 RID: 10322
		[Tooltip("Maximum time to wait in seconds before failing.")]
		public FsmFloat maxWait;

		// Token: 0x04002853 RID: 10323
		public FsmFloat desiredAccuracy;

		// Token: 0x04002854 RID: 10324
		public FsmFloat updateDistance;

		// Token: 0x04002855 RID: 10325
		[Tooltip("Event to send when the location services have started.")]
		public FsmEvent successEvent;

		// Token: 0x04002856 RID: 10326
		[Tooltip("Event to send if the location services fail to start.")]
		public FsmEvent failedEvent;
	}
}
