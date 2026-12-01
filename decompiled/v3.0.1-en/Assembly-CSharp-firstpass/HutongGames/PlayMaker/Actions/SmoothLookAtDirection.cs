using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008C0 RID: 2240
	[Tooltip("Smoothly Rotates a Game Object so its forward vector points in the specified Direction.")]
	[ActionCategory(ActionCategory.Transform)]
	public class SmoothLookAtDirection : FsmStateAction
	{
		// Token: 0x060039CA RID: 14794 RVA: 0x000F2F0C File Offset: 0x000F110C
		public override void Reset()
		{
			this.gameObject = null;
			this.targetDirection = new FsmVector3
			{
				UseVariable = true
			};
			this.minMagnitude = 0.1f;
			this.upVector = new FsmVector3
			{
				UseVariable = true
			};
			this.keepVertical = true;
			this.speed = 5f;
			this.lateUpdate = true;
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x000F2F7C File Offset: 0x000F117C
		public override void OnEnter()
		{
			this.previousGo = null;
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x000F2F88 File Offset: 0x000F1188
		public override void OnUpdate()
		{
			if (!this.lateUpdate)
			{
				this.DoSmoothLookAtDirection();
			}
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x000F2F9C File Offset: 0x000F119C
		public override void OnLateUpdate()
		{
			if (this.lateUpdate)
			{
				this.DoSmoothLookAtDirection();
			}
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x000F2FB0 File Offset: 0x000F11B0
		private void DoSmoothLookAtDirection()
		{
			if (this.targetDirection.IsNone)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.previousGo != ownerDefaultTarget)
			{
				this.lastRotation = ownerDefaultTarget.transform.rotation;
				this.desiredRotation = this.lastRotation;
				this.previousGo = ownerDefaultTarget;
			}
			Vector3 value = this.targetDirection.Value;
			if (this.keepVertical.Value)
			{
				value.y = 0f;
			}
			if (value.sqrMagnitude > this.minMagnitude.Value)
			{
				this.desiredRotation = Quaternion.LookRotation(value, (!this.upVector.IsNone) ? this.upVector.Value : Vector3.up);
			}
			this.lastRotation = Quaternion.Slerp(this.lastRotation, this.desiredRotation, this.speed.Value * Time.deltaTime);
			ownerDefaultTarget.transform.rotation = this.lastRotation;
		}

		// Token: 0x04002842 RID: 10306
		[Tooltip("The GameObject to rotate.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002843 RID: 10307
		[Tooltip("The direction to smoothly rotate towards.")]
		[RequiredField]
		public FsmVector3 targetDirection;

		// Token: 0x04002844 RID: 10308
		[Tooltip("Only rotate if Target Direction Vector length is greater than this threshold.")]
		public FsmFloat minMagnitude;

		// Token: 0x04002845 RID: 10309
		[Tooltip("Keep this vector pointing up as the GameObject rotates.")]
		public FsmVector3 upVector;

		// Token: 0x04002846 RID: 10310
		[Tooltip("Eliminate any tilt up/down as the GameObject rotates.")]
		[RequiredField]
		public FsmBool keepVertical;

		// Token: 0x04002847 RID: 10311
		[Tooltip("How quickly to rotate.")]
		[RequiredField]
		[HasFloatSlider(0.5f, 15f)]
		public FsmFloat speed;

		// Token: 0x04002848 RID: 10312
		[Tooltip("Perform in LateUpdate. This can help eliminate jitters in some situations.")]
		public bool lateUpdate;

		// Token: 0x04002849 RID: 10313
		private GameObject previousGo;

		// Token: 0x0400284A RID: 10314
		private Quaternion lastRotation;

		// Token: 0x0400284B RID: 10315
		private Quaternion desiredRotation;
	}
}
