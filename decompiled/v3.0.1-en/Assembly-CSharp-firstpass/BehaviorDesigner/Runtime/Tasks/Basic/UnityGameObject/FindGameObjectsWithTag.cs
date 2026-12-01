using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityGameObject
{
	// Token: 0x020000C4 RID: 196
	[TaskDescription("Finds a GameObject by tag. Returns Success.")]
	[TaskCategory("Basic/GameObject")]
	public class FindGameObjectsWithTag : Action
	{
		// Token: 0x06000437 RID: 1079 RVA: 0x0000EBCC File Offset: 0x0000CDCC
		public override TaskStatus OnUpdate()
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag(this.tag.Value);
			for (int i = 0; i < array.Length; i++)
			{
				this.storeValue.Value.Add(array[i]);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000EC14 File Offset: 0x0000CE14
		public override void OnReset()
		{
			this.tag.Value = null;
			this.storeValue.Value = null;
		}

		// Token: 0x040002CA RID: 714
		[Tooltip("The tag of the GameObject to find")]
		public SharedString tag;

		// Token: 0x040002CB RID: 715
		[RequiredField]
		[Tooltip("The objects found by name")]
		public SharedGameObjectList storeValue;
	}
}
