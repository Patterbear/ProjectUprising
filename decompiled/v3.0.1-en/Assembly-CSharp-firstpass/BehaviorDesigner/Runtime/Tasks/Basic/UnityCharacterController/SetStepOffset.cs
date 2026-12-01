using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000B7 RID: 183
	[TaskCategory("Basic/CharacterController")]
	[TaskDescription("Sets the step offset of the CharacterController. Returns Success.")]
	public class SetStepOffset : Action
	{
		// Token: 0x0600040C RID: 1036 RVA: 0x0000E61C File Offset: 0x0000C81C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0000E660 File Offset: 0x0000C860
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.characterController.stepOffset = this.stepOffset.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.stepOffset = 0f;
		}

		// Token: 0x040002AA RID: 682
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002AB RID: 683
		[Tooltip("The step offset of the CharacterController")]
		public SharedFloat stepOffset;

		// Token: 0x040002AC RID: 684
		private CharacterController characterController;

		// Token: 0x040002AD RID: 685
		private GameObject prevGameObject;
	}
}
