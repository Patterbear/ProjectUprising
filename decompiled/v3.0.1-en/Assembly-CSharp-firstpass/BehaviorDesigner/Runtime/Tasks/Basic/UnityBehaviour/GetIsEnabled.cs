using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityBehaviour
{
	// Token: 0x02000099 RID: 153
	[TaskDescription("Stores the enabled state of the object. Returns Success.")]
	[TaskCategory("Basic/Behaviour")]
	public class GetIsEnabled : Action
	{
		// Token: 0x06000396 RID: 918 RVA: 0x0000D27C File Offset: 0x0000B47C
		public override TaskStatus OnUpdate()
		{
			if (this.specifiedObject == null && !(this.specifiedObject.Value is Behaviour))
			{
				Debug.LogWarning("SpecifiedObject is null or not a subclass of UnityEngine.Behaviour");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = (this.specifiedObject.Value as Behaviour).enabled;
			return TaskStatus.Success;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000D2D8 File Offset: 0x0000B4D8
		public override void OnReset()
		{
			if (this.specifiedObject != null)
			{
				this.specifiedObject.Value = null;
			}
			this.storeValue = false;
		}

		// Token: 0x0400023A RID: 570
		[Tooltip("The Object to use")]
		public SharedObject specifiedObject;

		// Token: 0x0400023B RID: 571
		[RequiredField]
		[Tooltip("The enabled/disabled state")]
		public SharedBool storeValue;
	}
}
