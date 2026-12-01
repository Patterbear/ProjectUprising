using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000800 RID: 2048
	[Tooltip("Rotates a GameObject based on mouse movement. Minimum and Maximum values can be used to constrain the rotation.")]
	[ActionCategory(ActionCategory.Input)]
	public class MouseLook2 : FsmStateAction
	{
		// Token: 0x06003699 RID: 13977 RVA: 0x000E81E0 File Offset: 0x000E63E0
		public override void Reset()
		{
			this.gameObject = null;
			this.axes = MouseLook2.RotationAxes.MouseXAndY;
			this.sensitivityX = 15f;
			this.sensitivityY = 15f;
			this.minimumX = -360f;
			this.maximumX = 360f;
			this.minimumY = -60f;
			this.maximumY = 60f;
			this.everyFrame = true;
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x000E8264 File Offset: 0x000E6464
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

		// Token: 0x0600369B RID: 13979 RVA: 0x000E82CC File Offset: 0x000E64CC
		public override void OnUpdate()
		{
			this.DoMouseLook();
		}

		// Token: 0x0600369C RID: 13980 RVA: 0x000E82D4 File Offset: 0x000E64D4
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
			case MouseLook2.RotationAxes.MouseXAndY:
				transform.localEulerAngles = new Vector3(this.GetYRotation(), this.GetXRotation(), 0f);
				break;
			case MouseLook2.RotationAxes.MouseX:
				transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, this.GetXRotation(), 0f);
				break;
			case MouseLook2.RotationAxes.MouseY:
				transform.localEulerAngles = new Vector3(-this.GetYRotation(), transform.localEulerAngles.y, 0f);
				break;
			}
		}

		// Token: 0x0600369D RID: 13981 RVA: 0x000E839C File Offset: 0x000E659C
		private float GetXRotation()
		{
			this.rotationX += Input.GetAxis("Mouse X") * this.sensitivityX.Value;
			this.rotationX = MouseLook2.ClampAngle(this.rotationX, this.minimumX, this.maximumX);
			return this.rotationX;
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x000E83F0 File Offset: 0x000E65F0
		private float GetYRotation()
		{
			this.rotationY += Input.GetAxis("Mouse Y") * this.sensitivityY.Value;
			this.rotationY = MouseLook2.ClampAngle(this.rotationY, this.minimumY, this.maximumY);
			return this.rotationY;
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x000E8444 File Offset: 0x000E6644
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

		// Token: 0x04002508 RID: 9480
		[RequiredField]
		[Tooltip("The GameObject to rotate.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002509 RID: 9481
		[Tooltip("The axes to rotate around.")]
		public MouseLook2.RotationAxes axes;

		// Token: 0x0400250A RID: 9482
		[RequiredField]
		public FsmFloat sensitivityX;

		// Token: 0x0400250B RID: 9483
		[RequiredField]
		public FsmFloat sensitivityY;

		// Token: 0x0400250C RID: 9484
		[RequiredField]
		[HasFloatSlider(-360f, 360f)]
		public FsmFloat minimumX;

		// Token: 0x0400250D RID: 9485
		[RequiredField]
		[HasFloatSlider(-360f, 360f)]
		public FsmFloat maximumX;

		// Token: 0x0400250E RID: 9486
		[RequiredField]
		[HasFloatSlider(-360f, 360f)]
		public FsmFloat minimumY;

		// Token: 0x0400250F RID: 9487
		[HasFloatSlider(-360f, 360f)]
		[RequiredField]
		public FsmFloat maximumY;

		// Token: 0x04002510 RID: 9488
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002511 RID: 9489
		private float rotationX;

		// Token: 0x04002512 RID: 9490
		private float rotationY;

		// Token: 0x02000801 RID: 2049
		public enum RotationAxes
		{
			// Token: 0x04002514 RID: 9492
			MouseXAndY,
			// Token: 0x04002515 RID: 9493
			MouseX,
			// Token: 0x04002516 RID: 9494
			MouseY
		}
	}
}
