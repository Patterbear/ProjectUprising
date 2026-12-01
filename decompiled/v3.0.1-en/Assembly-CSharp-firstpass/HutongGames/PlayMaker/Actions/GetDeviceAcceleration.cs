using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A3 RID: 1955
	[Tooltip("Gets the last measured linear acceleration of a device and stores it in a Vector3 Variable.")]
	[ActionCategory(ActionCategory.Device)]
	public class GetDeviceAcceleration : FsmStateAction
	{
		// Token: 0x06003507 RID: 13575 RVA: 0x000E3630 File Offset: 0x000E1830
		public override void Reset()
		{
			this.storeVector = null;
			this.storeX = null;
			this.storeY = null;
			this.storeZ = null;
			this.multiplier = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x000E3668 File Offset: 0x000E1868
		public override void OnEnter()
		{
			this.DoGetDeviceAcceleration();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x000E3684 File Offset: 0x000E1884
		public override void OnUpdate()
		{
			this.DoGetDeviceAcceleration();
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x000E368C File Offset: 0x000E188C
		private void DoGetDeviceAcceleration()
		{
			Vector3 vector = new Vector3(Input.acceleration.x, Input.acceleration.y, Input.acceleration.z);
			if (!this.multiplier.IsNone)
			{
				vector *= this.multiplier.Value;
			}
			this.storeVector.Value = vector;
			this.storeX.Value = vector.x;
			this.storeY.Value = vector.y;
			this.storeZ.Value = vector.z;
		}

		// Token: 0x04002350 RID: 9040
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeVector;

		// Token: 0x04002351 RID: 9041
		[UIHint(UIHint.Variable)]
		public FsmFloat storeX;

		// Token: 0x04002352 RID: 9042
		[UIHint(UIHint.Variable)]
		public FsmFloat storeY;

		// Token: 0x04002353 RID: 9043
		[UIHint(UIHint.Variable)]
		public FsmFloat storeZ;

		// Token: 0x04002354 RID: 9044
		public FsmFloat multiplier;

		// Token: 0x04002355 RID: 9045
		public bool everyFrame;
	}
}
