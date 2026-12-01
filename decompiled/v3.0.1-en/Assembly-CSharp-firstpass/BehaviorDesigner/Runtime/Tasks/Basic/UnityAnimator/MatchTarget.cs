using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000067 RID: 103
	[TaskDescription("Automatically adjust the gameobject position and rotation so that the AvatarTarget reaches the matchPosition when the current state is at the specified progress. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class MatchTarget : Action
	{
		// Token: 0x060002CB RID: 715 RVA: 0x0000B01C File Offset: 0x0000921C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000B060 File Offset: 0x00009260
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.MatchTarget(this.matchPosition.Value, this.matchRotation.Value, this.targetBodyPart, new MatchTargetWeightMask(this.weightMaskPosition, this.weightMaskRotation), this.startNormalizedTime, this.targetNormalizedTime);
			return TaskStatus.Success;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000B0D0 File Offset: 0x000092D0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.matchPosition = Vector3.zero;
			this.matchRotation = Quaternion.identity;
			this.targetBodyPart = AvatarTarget.Root;
			this.weightMaskPosition = Vector3.zero;
			this.weightMaskRotation = 0f;
			this.startNormalizedTime = 0f;
			this.targetNormalizedTime = 1f;
		}

		// Token: 0x04000162 RID: 354
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000163 RID: 355
		[Tooltip("The position we want the body part to reach")]
		public SharedVector3 matchPosition;

		// Token: 0x04000164 RID: 356
		[Tooltip("The rotation in which we want the body part to be")]
		public SharedQuaternion matchRotation;

		// Token: 0x04000165 RID: 357
		[Tooltip("The body part that is involved in the match")]
		public AvatarTarget targetBodyPart;

		// Token: 0x04000166 RID: 358
		[Tooltip("Weights for matching position")]
		public Vector3 weightMaskPosition;

		// Token: 0x04000167 RID: 359
		[Tooltip("Weights for matching rotation")]
		public float weightMaskRotation;

		// Token: 0x04000168 RID: 360
		[Tooltip("Start time within the animation clip")]
		public float startNormalizedTime;

		// Token: 0x04000169 RID: 361
		[Tooltip("End time within the animation clip")]
		public float targetNormalizedTime = 1f;

		// Token: 0x0400016A RID: 362
		private Animator animator;

		// Token: 0x0400016B RID: 363
		private GameObject prevGameObject;
	}
}
