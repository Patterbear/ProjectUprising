using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000210 RID: 528
	public abstract class Composite : ParentTask
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0001FCA4 File Offset: 0x0001DEA4
		public AbortType AbortType
		{
			get
			{
				return this.abortType;
			}
		}

		// Token: 0x04000747 RID: 1863
		[Tooltip("Specifies the type of conditional abort. More information is located at http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=89.")]
		[SerializeField]
		protected AbortType abortType;
	}
}
