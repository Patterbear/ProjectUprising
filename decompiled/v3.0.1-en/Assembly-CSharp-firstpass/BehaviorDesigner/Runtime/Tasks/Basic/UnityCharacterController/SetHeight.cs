using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000B4 RID: 180
	[TaskCategory("Basic/CharacterController")]
	[TaskDescription("Sets the height of the CharacterController. Returns Success.")]
	public class SetHeight : Action
	{
		// Token: 0x06000400 RID: 1024 RVA: 0x0000E418 File Offset: 0x0000C618
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000E45C File Offset: 0x0000C65C
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.characterController.height = this.height.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0000E4A0 File Offset: 0x0000C6A0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.height = 0f;
		}

		// Token: 0x0400029E RID: 670
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400029F RID: 671
		[Tooltip("The height of the CharacterController")]
		public SharedFloat height;

		// Token: 0x040002A0 RID: 672
		private CharacterController characterController;

		// Token: 0x040002A1 RID: 673
		private GameObject prevGameObject;
	}
}
