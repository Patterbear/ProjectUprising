using System;
using System.Collections;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000251 RID: 593
	public class TaskCoroutine
	{
		// Token: 0x06000AC5 RID: 2757 RVA: 0x0002425C File Offset: 0x0002245C
		public TaskCoroutine(Behavior parent, IEnumerator coroutine, string coroutineName)
		{
			this.mParent = parent;
			this.mCoroutineEnumerator = coroutine;
			this.mCoroutineName = coroutineName;
			this.mCoroutine = parent.StartCoroutine(this.RunCoroutine());
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x0002428C File Offset: 0x0002248C
		public Coroutine Coroutine
		{
			get
			{
				return this.mCoroutine;
			}
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00024294 File Offset: 0x00022494
		public void Stop()
		{
			this.mStop = true;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x000242A0 File Offset: 0x000224A0
		public IEnumerator RunCoroutine()
		{
			while (!this.mStop)
			{
				if (this.mCoroutineEnumerator == null || !this.mCoroutineEnumerator.MoveNext())
				{
					break;
				}
				yield return this.mCoroutineEnumerator.Current;
			}
			this.mParent.TaskCoroutineEnded(this, this.mCoroutineName);
			yield break;
		}

		// Token: 0x040007E1 RID: 2017
		private IEnumerator mCoroutineEnumerator;

		// Token: 0x040007E2 RID: 2018
		private Coroutine mCoroutine;

		// Token: 0x040007E3 RID: 2019
		private Behavior mParent;

		// Token: 0x040007E4 RID: 2020
		private string mCoroutineName;

		// Token: 0x040007E5 RID: 2021
		private bool mStop;
	}
}
