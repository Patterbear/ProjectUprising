using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001BA RID: 442
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Gets the Angle between a GameObject's forward direction and a target. Returns Success.")]
	public class GetAngleToTarget : Action
	{
		// Token: 0x0600077F RID: 1919 RVA: 0x0001711C File Offset: 0x0001531C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00017160 File Offset: 0x00015360
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			Vector3 a;
			if (this.targetObject.Value != null)
			{
				a = this.targetObject.Value.transform.InverseTransformPoint(this.targetPosition.Value);
			}
			else
			{
				a = this.targetPosition.Value;
			}
			if (this.ignoreHeight.Value)
			{
				a.y = this.targetTransform.position.y;
			}
			Vector3 from = a - this.targetTransform.position;
			this.storeValue.Value = Vector3.Angle(from, this.targetTransform.forward);
			return TaskStatus.Success;
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0001722C File Offset: 0x0001542C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.targetObject = null;
			this.targetPosition = Vector3.zero;
			this.ignoreHeight = true;
			this.storeValue = 0f;
		}

		// Token: 0x040005E6 RID: 1510
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040005E7 RID: 1511
		[Tooltip("The target object to measure the angle to. If null the targetPosition will be used.")]
		public SharedGameObject targetObject;

		// Token: 0x040005E8 RID: 1512
		[Tooltip("The world position to measure an angle to. If the targetObject is also not null, this value is used as an offset from that object's position.")]
		public SharedVector3 targetPosition;

		// Token: 0x040005E9 RID: 1513
		[Tooltip("Ignore height differences when calculating the angle?")]
		public SharedBool ignoreHeight = true;

		// Token: 0x040005EA RID: 1514
		[Tooltip("The angle to the target")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x040005EB RID: 1515
		private Transform targetTransform;

		// Token: 0x040005EC RID: 1516
		private GameObject prevGameObject;
	}
}
