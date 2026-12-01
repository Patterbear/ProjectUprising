using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000AA RID: 170
	[TaskDescription("Stores the center of the CharacterController. Returns Success.")]
	[TaskCategory("Basic/CharacterController")]
	public class GetCenter : Action
	{
		// Token: 0x060003D7 RID: 983 RVA: 0x0000DD74 File Offset: 0x0000BF74
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.center;
			return TaskStatus.Success;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0000DDFC File Offset: 0x0000BFFC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x04000277 RID: 631
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000278 RID: 632
		[RequiredField]
		[Tooltip("The center of the CharacterController")]
		public SharedVector3 storeValue;

		// Token: 0x04000279 RID: 633
		private CharacterController characterController;

		// Token: 0x0400027A RID: 634
		private GameObject prevGameObject;
	}
}
