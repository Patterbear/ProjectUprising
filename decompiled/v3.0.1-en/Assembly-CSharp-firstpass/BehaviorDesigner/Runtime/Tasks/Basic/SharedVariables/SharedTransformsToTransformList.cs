using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x020001A5 RID: 421
	[TaskCategory("Basic/SharedVariable")]
	[TaskDescription("Sets the SharedTransformList values from the Transforms. Returns Success.")]
	public class SharedTransformsToTransformList : Action
	{
		// Token: 0x06000738 RID: 1848 RVA: 0x00016720 File Offset: 0x00014920
		public override void OnAwake()
		{
			this.storedTransformList.Value = new List<Transform>();
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00016734 File Offset: 0x00014934
		public override TaskStatus OnUpdate()
		{
			if (this.transforms == null || this.transforms.Length == 0)
			{
				return TaskStatus.Failure;
			}
			this.storedTransformList.Value.Clear();
			for (int i = 0; i < this.transforms.Length; i++)
			{
				this.storedTransformList.Value.Add(this.transforms[i].Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x000167A4 File Offset: 0x000149A4
		public override void OnReset()
		{
			this.transforms = null;
			this.storedTransformList = null;
		}

		// Token: 0x040005AD RID: 1453
		[Tooltip("The Transforms value")]
		public SharedTransform[] transforms;

		// Token: 0x040005AE RID: 1454
		[Tooltip("The SharedTransformList to set")]
		[RequiredField]
		public SharedTransformList storedTransformList;
	}
}
