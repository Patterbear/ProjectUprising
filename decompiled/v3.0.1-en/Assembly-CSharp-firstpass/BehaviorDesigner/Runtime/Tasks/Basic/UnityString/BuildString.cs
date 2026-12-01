using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityString
{
	// Token: 0x020001AA RID: 426
	[TaskDescription("Creates a string from multiple other strings.")]
	[TaskCategory("Basic/String")]
	public class BuildString : Action
	{
		// Token: 0x0600074C RID: 1868 RVA: 0x00016A64 File Offset: 0x00014C64
		public override TaskStatus OnUpdate()
		{
			for (int i = 0; i < this.source.Length; i++)
			{
				SharedString sharedString = this.storeResult;
				sharedString.Value += this.source[i];
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00016AAC File Offset: 0x00014CAC
		public override void OnReset()
		{
			this.source = null;
			this.storeResult = null;
		}

		// Token: 0x040005BF RID: 1471
		[Tooltip("The array of strings")]
		public SharedString[] source;

		// Token: 0x040005C0 RID: 1472
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedString storeResult;
	}
}
