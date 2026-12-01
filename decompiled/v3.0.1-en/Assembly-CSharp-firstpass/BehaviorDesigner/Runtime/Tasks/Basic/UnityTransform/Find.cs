using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001B8 RID: 440
	[TaskDescription("Finds a transform by name. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class Find : Action
	{
		// Token: 0x06000777 RID: 1911 RVA: 0x00016FB0 File Offset: 0x000151B0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00016FF4 File Offset: 0x000151F4
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.Find(this.transformName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00017040 File Offset: 0x00015240
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.transformName = null;
			this.storeValue = null;
		}

		// Token: 0x040005DC RID: 1500
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040005DD RID: 1501
		[Tooltip("The transform name to find")]
		public SharedString transformName;

		// Token: 0x040005DE RID: 1502
		[RequiredField]
		[Tooltip("The object found by name")]
		public SharedTransform storeValue;

		// Token: 0x040005DF RID: 1503
		private Transform targetTransform;

		// Token: 0x040005E0 RID: 1504
		private GameObject prevGameObject;
	}
}
