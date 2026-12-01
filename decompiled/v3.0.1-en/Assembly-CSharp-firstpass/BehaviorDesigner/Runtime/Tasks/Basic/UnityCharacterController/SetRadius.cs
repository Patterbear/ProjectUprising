using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000B5 RID: 181
	[TaskDescription("Sets the radius of the CharacterController. Returns Success.")]
	[TaskCategory("Basic/CharacterController")]
	public class SetRadius : Action
	{
		// Token: 0x06000404 RID: 1028 RVA: 0x0000E4C4 File Offset: 0x0000C6C4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0000E508 File Offset: 0x0000C708
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.characterController.radius = this.radius.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000E54C File Offset: 0x0000C74C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.radius = 0f;
		}

		// Token: 0x040002A2 RID: 674
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002A3 RID: 675
		[Tooltip("The radius of the CharacterController")]
		public SharedFloat radius;

		// Token: 0x040002A4 RID: 676
		private CharacterController characterController;

		// Token: 0x040002A5 RID: 677
		private GameObject prevGameObject;
	}
}
