using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000AB RID: 171
	[TaskCategory("Basic/CharacterController")]
	[TaskDescription("Stores the height of the CharacterController. Returns Success.")]
	public class GetHeight : Action
	{
		// Token: 0x060003DB RID: 987 RVA: 0x0000DE20 File Offset: 0x0000C020
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000DE64 File Offset: 0x0000C064
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.height;
			return TaskStatus.Success;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000DEA8 File Offset: 0x0000C0A8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0400027B RID: 635
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400027C RID: 636
		[RequiredField]
		[Tooltip("The height of the CharacterController")]
		public SharedFloat storeValue;

		// Token: 0x0400027D RID: 637
		private CharacterController characterController;

		// Token: 0x0400027E RID: 638
		private GameObject prevGameObject;
	}
}
