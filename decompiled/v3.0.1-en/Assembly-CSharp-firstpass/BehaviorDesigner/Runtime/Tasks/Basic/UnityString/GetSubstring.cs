using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityString
{
	// Token: 0x020001AF RID: 431
	[TaskCategory("Basic/String")]
	[TaskDescription("Stores a substring of the target string")]
	public class GetSubstring : Action
	{
		// Token: 0x0600075C RID: 1884 RVA: 0x00016CCC File Offset: 0x00014ECC
		public override TaskStatus OnUpdate()
		{
			if (this.length.Value != -1)
			{
				this.storeResult.Value = this.targetString.Value.Substring(this.startIndex.Value, this.length.Value);
			}
			else
			{
				this.storeResult.Value = this.targetString.Value.Substring(this.startIndex.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00016D48 File Offset: 0x00014F48
		public override void OnReset()
		{
			this.targetString = string.Empty;
			this.startIndex = 0;
			this.length = -1;
			this.storeResult = string.Empty;
		}

		// Token: 0x040005CC RID: 1484
		[Tooltip("The target string")]
		public SharedString targetString;

		// Token: 0x040005CD RID: 1485
		[Tooltip("The start substring index")]
		public SharedInt startIndex = 0;

		// Token: 0x040005CE RID: 1486
		[Tooltip("The length of the substring. Don't use if -1")]
		public SharedInt length = -1;

		// Token: 0x040005CF RID: 1487
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedString storeResult;
	}
}
