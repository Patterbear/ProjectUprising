using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200073D RID: 1853
	[Tooltip("Sends an Event based on the Orientation of the mobile device.")]
	[ActionCategory(ActionCategory.Device)]
	public class DeviceOrientationEvent : FsmStateAction
	{
		// Token: 0x0600338C RID: 13196 RVA: 0x000DE210 File Offset: 0x000DC410
		public override void Reset()
		{
			this.orientation = DeviceOrientation.Portrait;
			this.sendEvent = null;
			this.everyFrame = false;
		}

		// Token: 0x0600338D RID: 13197 RVA: 0x000DE228 File Offset: 0x000DC428
		public override void OnEnter()
		{
			this.DoDetectDeviceOrientation();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x000DE244 File Offset: 0x000DC444
		public override void OnUpdate()
		{
			this.DoDetectDeviceOrientation();
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x000DE24C File Offset: 0x000DC44C
		private void DoDetectDeviceOrientation()
		{
			if (Input.deviceOrientation == this.orientation)
			{
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x040021AA RID: 8618
		[Tooltip("Note: If device is physically situated between discrete positions, as when (for example) rotated diagonally, system will report Unknown orientation.")]
		public DeviceOrientation orientation;

		// Token: 0x040021AB RID: 8619
		[Tooltip("The event to send if the device orientation matches Orientation.")]
		public FsmEvent sendEvent;

		// Token: 0x040021AC RID: 8620
		[Tooltip("Repeat every frame. Useful if you want to wait for the orientation to be true.")]
		public bool everyFrame;
	}
}
