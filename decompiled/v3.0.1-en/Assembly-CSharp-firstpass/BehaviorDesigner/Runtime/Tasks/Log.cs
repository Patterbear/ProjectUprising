using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000041 RID: 65
	[TaskDescription("Log is a simple task which will output the specified text and return success. It can be used for debugging.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=16")]
	[TaskIcon("{SkinColor}LogIcon.png")]
	public class Log : Action
	{
		// Token: 0x06000238 RID: 568 RVA: 0x00009010 File Offset: 0x00007210
		public override TaskStatus OnUpdate()
		{
			if (this.logError.Value)
			{
				Debug.LogError(this.text);
			}
			else
			{
				Debug.Log(this.text);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000904C File Offset: 0x0000724C
		public override void OnReset()
		{
			this.text = string.Empty;
			this.logError = false;
		}

		// Token: 0x040000B6 RID: 182
		[Tooltip("Text to output to the log")]
		public SharedString text;

		// Token: 0x040000B7 RID: 183
		[Tooltip("Is this text an error?")]
		public SharedBool logError;
	}
}
