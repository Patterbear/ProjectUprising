using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000B3 RID: 179
	[TaskDescription("Sets the center of the CharacterController. Returns Success.")]
	[TaskCategory("Basic/CharacterController")]
	public class SetCenter : Action
	{
		// Token: 0x060003FC RID: 1020 RVA: 0x0000E36C File Offset: 0x0000C56C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000E3B0 File Offset: 0x0000C5B0
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.characterController.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000E3F4 File Offset: 0x0000C5F4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x0400029A RID: 666
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400029B RID: 667
		[Tooltip("The center of the CharacterController")]
		public SharedVector3 center;

		// Token: 0x0400029C RID: 668
		private CharacterController characterController;

		// Token: 0x0400029D RID: 669
		private GameObject prevGameObject;
	}
}
