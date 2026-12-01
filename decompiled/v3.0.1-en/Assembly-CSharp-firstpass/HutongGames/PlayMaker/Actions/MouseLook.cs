using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007FE RID: 2046
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Rotates a GameObject based on mouse movement. Minimum and Maximum values can be used to constrain the rotation.")]
	public class MouseLook : FsmStateAction
	{
		// Token: 0x06003691 RID: 13969 RVA: 0x000E7F20 File Offset: 0x000E6120
		public override void Reset()
		{
			this.gameObject = null;
			this.axes = MouseLook.RotationAxes.MouseXAndY;
			this.sensitivityX = 15f;
			this.sensitivityY = 15f;
			this.minimumX = new FsmFloat
			{
				UseVariable = true
			};
			this.maximumX = new FsmFloat
			{
				UseVariable = true
			};
			this.minimumY = -60f;
			this.maximumY = 60f;
			this.everyFrame = true;
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x000E7FAC File Offset: 0x000E61AC
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			if (ownerDefaultTarget.GetComponent<Rigidbody>())
			{
				ownerDefaultTarget.GetComponent<Rigidbody>().freezeRotation = true;
			}
			this.DoMouseLook();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x000E8014 File Offset: 0x000E6214
		public override void OnUpdate()
		{
			this.DoMouseLook();
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x000E801C File Offset: 0x000E621C
		private void DoMouseLook()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Transform transform = ownerDefaultTarget.transform;
			switch (this.axes)
			{
			case MouseLook.RotationAxes.MouseXAndY:
				transform.localEulerAngles = new Vector3(this.GetYRotation(), this.GetXRotation(), 0f);
				break;
			case MouseLook.RotationAxes.MouseX:
				transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, this.GetXRotation(), 0f);
				break;
			case MouseLook.RotationAxes.MouseY:
				transform.localEulerAngles = new Vector3(-this.GetYRotation(), transform.localEulerAngles.y, 0f);
				break;
			}
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x000E80E4 File Offset: 0x000E62E4
		private float GetXRotation()
		{
			this.rotationX += Input.GetAxis("Mouse X") * this.sensitivityX.Value;
			this.rotationX = MouseLook.ClampAngle(this.rotationX, this.minimumX, this.maximumX);
			return this.rotationX;
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x000E8138 File Offset: 0x000E6338
		private float GetYRotation()
		{
			this.rotationY += Input.GetAxis("Mouse Y") * this.sensitivityY.Value;
			this.rotationY = MouseLook.ClampAngle(this.rotationY, this.minimumY, this.maximumY);
			return this.rotationY;
		}

		// Token: 0x06003697 RID: 13975 RVA: 0x000E818C File Offset: 0x000E638C
		private static float ClampAngle(float angle, FsmFloat min, FsmFloat max)
		{
			if (!min.IsNone && angle < min.Value)
			{
				angle = min.Value;
			}
			if (!max.IsNone && angle > max.Value)
			{
				angle = max.Value;
			}
			return angle;
		}

		// Token: 0x040024F9 RID: 9465
		[RequiredField]
		[Tooltip("The GameObject to rotate.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024FA RID: 9466
		[Tooltip("The axes to rotate around.")]
		public MouseLook.RotationAxes axes;

		// Token: 0x040024FB RID: 9467
		[RequiredField]
		public FsmFloat sensitivityX;

		// Token: 0x040024FC RID: 9468
		[RequiredField]
		public FsmFloat sensitivityY;

		// Token: 0x040024FD RID: 9469
		[HasFloatSlider(-360f, 360f)]
		[Tooltip("Clamp rotation around X axis. Set to None for no clamping.")]
		public FsmFloat minimumX;

		// Token: 0x040024FE RID: 9470
		[HasFloatSlider(-360f, 360f)]
		[Tooltip("Clamp rotation around X axis. Set to None for no clamping.")]
		public FsmFloat maximumX;

		// Token: 0x040024FF RID: 9471
		[HasFloatSlider(-360f, 360f)]
		[Tooltip("Clamp rotation around Y axis. Set to None for no clamping.")]
		public FsmFloat minimumY;

		// Token: 0x04002500 RID: 9472
		[Tooltip("Clamp rotation around Y axis. Set to None for no clamping.")]
		[HasFloatSlider(-360f, 360f)]
		public FsmFloat maximumY;

		// Token: 0x04002501 RID: 9473
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002502 RID: 9474
		private float rotationX;

		// Token: 0x04002503 RID: 9475
		private float rotationY;

		// Token: 0x020007FF RID: 2047
		public enum RotationAxes
		{
			// Token: 0x04002505 RID: 9477
			MouseXAndY,
			// Token: 0x04002506 RID: 9478
			MouseX,
			// Token: 0x04002507 RID: 9479
			MouseY
		}
	}
}
