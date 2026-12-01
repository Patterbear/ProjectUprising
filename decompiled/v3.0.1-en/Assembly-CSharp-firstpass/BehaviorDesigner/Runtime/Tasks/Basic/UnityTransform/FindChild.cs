using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001B9 RID: 441
	[TaskDescription("Finds a child transform by name. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class FindChild : Action
	{
		// Token: 0x0600077B RID: 1915 RVA: 0x00017060 File Offset: 0x00015260
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x000170A4 File Offset: 0x000152A4
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.FindChild(this.transformName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x000170F0 File Offset: 0x000152F0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.transformName = null;
			this.storeValue = null;
		}

		// Token: 0x040005E1 RID: 1505
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040005E2 RID: 1506
		[Tooltip("The transform name to find")]
		public SharedString transformName;

		// Token: 0x040005E3 RID: 1507
		[RequiredField]
		[Tooltip("The object found by name")]
		public SharedTransform storeValue;

		// Token: 0x040005E4 RID: 1508
		private Transform targetTransform;

		// Token: 0x040005E5 RID: 1509
		private GameObject prevGameObject;
	}
}
