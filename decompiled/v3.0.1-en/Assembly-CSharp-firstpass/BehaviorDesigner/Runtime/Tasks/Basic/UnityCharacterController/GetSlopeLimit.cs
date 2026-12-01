using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000AD RID: 173
	[TaskCategory("Basic/CharacterController")]
	[TaskDescription("Stores the slope limit of the CharacterController. Returns Success.")]
	public class GetSlopeLimit : Action
	{
		// Token: 0x060003E3 RID: 995 RVA: 0x0000DF78 File Offset: 0x0000C178
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000DFBC File Offset: 0x0000C1BC
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.slopeLimit;
			return TaskStatus.Success;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0000E000 File Offset: 0x0000C200
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x04000283 RID: 643
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000284 RID: 644
		[Tooltip("The slope limit of the CharacterController")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x04000285 RID: 645
		private CharacterController characterController;

		// Token: 0x04000286 RID: 646
		private GameObject prevGameObject;
	}
}
