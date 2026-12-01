using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008BE RID: 2238
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Action version of Unity's Smooth Follow script.")]
	public class SmoothFollowAction : FsmStateAction
	{
		// Token: 0x060039C2 RID: 14786 RVA: 0x000F2A28 File Offset: 0x000F0C28
		public override void Reset()
		{
			this.gameObject = null;
			this.targetObject = null;
			this.distance = 10f;
			this.height = 5f;
			this.heightDamping = 2f;
			this.rotationDamping = 3f;
		}

		// Token: 0x060039C3 RID: 14787 RVA: 0x000F2A84 File Offset: 0x000F0C84
		public override void OnLateUpdate()
		{
			if (this.targetObject.Value == null)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.cachedObect != ownerDefaultTarget)
			{
				this.cachedObect = ownerDefaultTarget;
				this.myTransform = ownerDefaultTarget.transform;
				this.targetTransform = this.targetObject.Value.transform;
			}
			float y = this.targetTransform.eulerAngles.y;
			float b = this.targetTransform.position.y + this.height.Value;
			float num = this.myTransform.eulerAngles.y;
			float num2 = this.myTransform.position.y;
			num = Mathf.LerpAngle(num, y, this.rotationDamping.Value * Time.deltaTime);
			num2 = Mathf.Lerp(num2, b, this.heightDamping.Value * Time.deltaTime);
			Quaternion rotation = Quaternion.Euler(0f, num, 0f);
			this.myTransform.position = this.targetTransform.position;
			this.myTransform.position -= rotation * Vector3.forward * this.distance.Value;
			this.myTransform.position = new Vector3(this.myTransform.position.x, num2, this.myTransform.position.z);
			this.myTransform.LookAt(this.targetTransform);
		}

		// Token: 0x0400282D RID: 10285
		[Tooltip("The game object to control. E.g. The camera.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400282E RID: 10286
		[Tooltip("The GameObject to follow.")]
		public FsmGameObject targetObject;

		// Token: 0x0400282F RID: 10287
		[Tooltip("The distance in the x-z plane to the target.")]
		[RequiredField]
		public FsmFloat distance;

		// Token: 0x04002830 RID: 10288
		[Tooltip("The height we want the camera to be above the target")]
		[RequiredField]
		public FsmFloat height;

		// Token: 0x04002831 RID: 10289
		[RequiredField]
		[Tooltip("How much to dampen height movement.")]
		public FsmFloat heightDamping;

		// Token: 0x04002832 RID: 10290
		[Tooltip("How much to dampen rotation changes.")]
		[RequiredField]
		public FsmFloat rotationDamping;

		// Token: 0x04002833 RID: 10291
		private GameObject cachedObect;

		// Token: 0x04002834 RID: 10292
		private Transform myTransform;

		// Token: 0x04002835 RID: 10293
		private Transform targetTransform;
	}
}
