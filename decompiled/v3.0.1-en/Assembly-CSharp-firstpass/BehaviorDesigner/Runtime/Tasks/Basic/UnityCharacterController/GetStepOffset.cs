using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000AE RID: 174
	[TaskCategory("Basic/CharacterController")]
	[TaskDescription("Stores the step offset of the CharacterController. Returns Success.")]
	public class GetStepOffset : Action
	{
		// Token: 0x060003E7 RID: 999 RVA: 0x0000E024 File Offset: 0x0000C224
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000E068 File Offset: 0x0000C268
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.stepOffset;
			return TaskStatus.Success;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000E0AC File Offset: 0x0000C2AC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x04000287 RID: 647
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000288 RID: 648
		[Tooltip("The step offset of the CharacterController")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x04000289 RID: 649
		private CharacterController characterController;

		// Token: 0x0400028A RID: 650
		private GameObject prevGameObject;
	}
}
