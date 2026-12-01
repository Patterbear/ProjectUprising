using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000C6 RID: 198
	[TaskDescription("Returns the component of Type type if the game object has one attached, null if it doesn't. Returns Success.")]
	[TaskCategory("Basic/GameObject")]
	public class GetComponent : Action
	{
		// Token: 0x0600043D RID: 1085 RVA: 0x0000EC7C File Offset: 0x0000CE7C
		public override TaskStatus OnUpdate()
		{
			this.storeValue.Value = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(this.type.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000ECB8 File Offset: 0x0000CEB8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.type.Value = string.Empty;
			this.storeValue.Value = null;
		}

		// Token: 0x040002CE RID: 718
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002CF RID: 719
		[Tooltip("The type of component")]
		public SharedString type;

		// Token: 0x040002D0 RID: 720
		[RequiredField]
		[Tooltip("The component")]
		public SharedObject storeValue;
	}
}
