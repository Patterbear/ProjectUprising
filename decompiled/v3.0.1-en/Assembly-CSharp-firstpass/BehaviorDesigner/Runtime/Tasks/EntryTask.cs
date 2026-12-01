using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000232 RID: 562
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=23")]
	[TaskIcon("{SkinColor}EntryIcon.png")]
	public class EntryTask : ParentTask
	{
		// Token: 0x06000A27 RID: 2599 RVA: 0x00022A7C File Offset: 0x00020C7C
		public override int MaxChildren()
		{
			return 1;
		}
	}
}
