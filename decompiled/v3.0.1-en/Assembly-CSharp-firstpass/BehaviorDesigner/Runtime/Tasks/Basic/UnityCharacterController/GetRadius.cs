using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000AC RID: 172
	[TaskDescription("Stores the radius of the CharacterController. Returns Success.")]
	[TaskCategory("Basic/CharacterController")]
	public class GetRadius : Action
	{
		// Token: 0x060003DF RID: 991 RVA: 0x0000DECC File Offset: 0x0000C0CC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000DF10 File Offset: 0x0000C110
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.radius;
			return TaskStatus.Success;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000DF54 File Offset: 0x0000C154
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0400027F RID: 639
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000280 RID: 640
		[RequiredField]
		[Tooltip("The radius of the CharacterController")]
		public SharedFloat storeValue;

		// Token: 0x04000281 RID: 641
		private CharacterController characterController;

		// Token: 0x04000282 RID: 642
		private GameObject prevGameObject;
	}
}
