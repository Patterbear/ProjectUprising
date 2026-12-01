using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000C5 RID: 197
	[TaskCategory("Basic/GameObject")]
	[TaskDescription("Finds a GameObject by tag. Returns Success.")]
	public class FindWithTag : Action
	{
		// Token: 0x0600043A RID: 1082 RVA: 0x0000EC38 File Offset: 0x0000CE38
		public override TaskStatus OnUpdate()
		{
			this.storeValue.Value = GameObject.FindWithTag(this.tag.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000EC58 File Offset: 0x0000CE58
		public override void OnReset()
		{
			this.tag.Value = null;
			this.storeValue.Value = null;
		}

		// Token: 0x040002CC RID: 716
		[Tooltip("The tag of the GameObject to find")]
		public SharedString tag;

		// Token: 0x040002CD RID: 717
		[RequiredField]
		[Tooltip("The object found by name")]
		public SharedGameObject storeValue;
	}
}
