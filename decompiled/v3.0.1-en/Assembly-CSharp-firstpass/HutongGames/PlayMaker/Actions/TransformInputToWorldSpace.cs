using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008D2 RID: 2258
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Transforms 2d input into a 3d world space vector. E.g., can be used to transform input from a touch joystick to a movement vector.")]
	public class TransformInputToWorldSpace : FsmStateAction
	{
		// Token: 0x06003A15 RID: 14869 RVA: 0x000F44C0 File Offset: 0x000F26C0
		public override void Reset()
		{
			this.horizontalInput = null;
			this.verticalInput = null;
			this.multiplier = 1f;
			this.mapToPlane = TransformInputToWorldSpace.AxisPlane.XZ;
			this.storeVector = null;
			this.storeMagnitude = null;
		}

		// Token: 0x06003A16 RID: 14870 RVA: 0x000F44F8 File Offset: 0x000F26F8
		public override void OnUpdate()
		{
			Vector3 a = default(Vector3);
			Vector3 a2 = default(Vector3);
			if (this.relativeTo.Value == null)
			{
				switch (this.mapToPlane)
				{
				case TransformInputToWorldSpace.AxisPlane.XZ:
					a = Vector3.forward;
					a2 = Vector3.right;
					break;
				case TransformInputToWorldSpace.AxisPlane.XY:
					a = Vector3.up;
					a2 = Vector3.right;
					break;
				case TransformInputToWorldSpace.AxisPlane.YZ:
					a = Vector3.up;
					a2 = Vector3.forward;
					break;
				}
			}
			else
			{
				Transform transform = this.relativeTo.Value.transform;
				switch (this.mapToPlane)
				{
				case TransformInputToWorldSpace.AxisPlane.XZ:
					a = transform.TransformDirection(Vector3.forward);
					a.y = 0f;
					a = a.normalized;
					a2 = new Vector3(a.z, 0f, -a.x);
					break;
				case TransformInputToWorldSpace.AxisPlane.XY:
				case TransformInputToWorldSpace.AxisPlane.YZ:
					a = Vector3.up;
					a.z = 0f;
					a = a.normalized;
					a2 = transform.TransformDirection(Vector3.right);
					break;
				}
			}
			float d = (!this.horizontalInput.IsNone) ? this.horizontalInput.Value : 0f;
			float d2 = (!this.verticalInput.IsNone) ? this.verticalInput.Value : 0f;
			Vector3 vector = d * a2 + d2 * a;
			vector *= this.multiplier.Value;
			this.storeVector.Value = vector;
			if (!this.storeMagnitude.IsNone)
			{
				this.storeMagnitude.Value = vector.magnitude;
			}
		}

		// Token: 0x040028A6 RID: 10406
		[Tooltip("The horizontal input.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat horizontalInput;

		// Token: 0x040028A7 RID: 10407
		[Tooltip("The vertical input.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat verticalInput;

		// Token: 0x040028A8 RID: 10408
		[Tooltip("Input axis are reported in the range -1 to 1, this multiplier lets you set a new range.")]
		public FsmFloat multiplier;

		// Token: 0x040028A9 RID: 10409
		[RequiredField]
		[Tooltip("The world plane to map the 2d input onto.")]
		public TransformInputToWorldSpace.AxisPlane mapToPlane;

		// Token: 0x040028AA RID: 10410
		[Tooltip("Make the result relative to a GameObject, typically the main camera.")]
		public FsmGameObject relativeTo;

		// Token: 0x040028AB RID: 10411
		[Tooltip("Store the direction vector.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 storeVector;

		// Token: 0x040028AC RID: 10412
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the length of the direction vector.")]
		public FsmFloat storeMagnitude;

		// Token: 0x020008D3 RID: 2259
		public enum AxisPlane
		{
			// Token: 0x040028AE RID: 10414
			XZ,
			// Token: 0x040028AF RID: 10415
			XY,
			// Token: 0x040028B0 RID: 10416
			YZ
		}
	}
}
