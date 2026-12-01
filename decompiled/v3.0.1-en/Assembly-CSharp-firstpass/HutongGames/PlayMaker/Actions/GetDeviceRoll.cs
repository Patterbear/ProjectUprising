using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A4 RID: 1956
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Gets the rotation of the device around its z axis (into the screen). For example when you steer with the iPhone in a driving game.")]
	public class GetDeviceRoll : FsmStateAction
	{
		// Token: 0x0600350C RID: 13580 RVA: 0x000E3734 File Offset: 0x000E1934
		public override void Reset()
		{
			this.baseOrientation = GetDeviceRoll.BaseOrientation.LandscapeLeft;
			this.storeAngle = null;
			this.limitAngle = new FsmFloat
			{
				UseVariable = true
			};
			this.smoothing = 5f;
			this.everyFrame = true;
		}

		// Token: 0x0600350D RID: 13581 RVA: 0x000E377C File Offset: 0x000E197C
		public override void OnEnter()
		{
			this.DoGetDeviceRoll();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600350E RID: 13582 RVA: 0x000E3798 File Offset: 0x000E1998
		public override void OnUpdate()
		{
			this.DoGetDeviceRoll();
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x000E37A0 File Offset: 0x000E19A0
		private void DoGetDeviceRoll()
		{
			float x = Input.acceleration.x;
			float y = Input.acceleration.y;
			float num = 0f;
			switch (this.baseOrientation)
			{
			case GetDeviceRoll.BaseOrientation.Portrait:
				num = -Mathf.Atan2(x, -y);
				break;
			case GetDeviceRoll.BaseOrientation.LandscapeLeft:
				num = Mathf.Atan2(y, -x);
				break;
			case GetDeviceRoll.BaseOrientation.LandscapeRight:
				num = -Mathf.Atan2(y, x);
				break;
			}
			if (!this.limitAngle.IsNone)
			{
				num = Mathf.Clamp(57.29578f * num, -this.limitAngle.Value, this.limitAngle.Value);
			}
			if (this.smoothing.Value > 0f)
			{
				num = Mathf.LerpAngle(this.lastZAngle, num, this.smoothing.Value * Time.deltaTime);
			}
			this.lastZAngle = num;
			this.storeAngle.Value = num;
		}

		// Token: 0x04002356 RID: 9046
		[Tooltip("How the user is expected to hold the device (where angle will be zero).")]
		public GetDeviceRoll.BaseOrientation baseOrientation;

		// Token: 0x04002357 RID: 9047
		[UIHint(UIHint.Variable)]
		public FsmFloat storeAngle;

		// Token: 0x04002358 RID: 9048
		public FsmFloat limitAngle;

		// Token: 0x04002359 RID: 9049
		public FsmFloat smoothing;

		// Token: 0x0400235A RID: 9050
		public bool everyFrame;

		// Token: 0x0400235B RID: 9051
		private float lastZAngle;

		// Token: 0x020007A5 RID: 1957
		public enum BaseOrientation
		{
			// Token: 0x0400235D RID: 9053
			Portrait,
			// Token: 0x0400235E RID: 9054
			LandscapeLeft,
			// Token: 0x0400235F RID: 9055
			LandscapeRight
		}
	}
}
