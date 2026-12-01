using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityBehaviour
{
	// Token: 0x0200009A RID: 154
	[TaskCategory("Basic/Behaviour")]
	[TaskDescription("Returns Success if the object is enabled, otherwise Failure.")]
	public class IsEnabled : Conditional
	{
		// Token: 0x06000399 RID: 921 RVA: 0x0000D308 File Offset: 0x0000B508
		public override TaskStatus OnUpdate()
		{
			if (this.specifiedObject == null && !(this.specifiedObject.Value is Behaviour))
			{
				Debug.LogWarning("SpecifiedObject is null or not a subclass of UnityEngine.Behaviour");
				return TaskStatus.Failure;
			}
			return (!(this.specifiedObject.Value as Behaviour).enabled) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0000D364 File Offset: 0x0000B564
		public override void OnReset()
		{
			if (this.specifiedObject != null)
			{
				this.specifiedObject.Value = null;
			}
		}

		// Token: 0x0400023C RID: 572
		[Tooltip("The Object to use")]
		public SharedObject specifiedObject;
	}
}
