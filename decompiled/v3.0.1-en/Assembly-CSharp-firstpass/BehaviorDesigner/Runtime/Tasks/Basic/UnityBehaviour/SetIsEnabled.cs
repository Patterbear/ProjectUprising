using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityBehaviour
{
	// Token: 0x0200009B RID: 155
	[TaskDescription("Enables/Disables the object. Returns Success.")]
	[TaskCategory("Basic/Behaviour")]
	public class SetIsEnabled : Action
	{
		// Token: 0x0600039C RID: 924 RVA: 0x0000D388 File Offset: 0x0000B588
		public override TaskStatus OnUpdate()
		{
			if (this.specifiedObject == null && !(this.specifiedObject.Value is Behaviour))
			{
				Debug.LogWarning("SpecifiedObject is null or not a subclass of UnityEngine.Behaviour");
				return TaskStatus.Failure;
			}
			(this.specifiedObject.Value as Behaviour).enabled = this.enabled.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000D3E4 File Offset: 0x0000B5E4
		public override void OnReset()
		{
			if (this.specifiedObject != null)
			{
				this.specifiedObject.Value = null;
			}
			this.enabled = false;
		}

		// Token: 0x0400023D RID: 573
		[Tooltip("The Object to use")]
		public SharedObject specifiedObject;

		// Token: 0x0400023E RID: 574
		[Tooltip("The enabled/disabled state")]
		public SharedBool enabled;
	}
}
