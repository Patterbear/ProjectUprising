using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x020001B5 RID: 437
	public class ConditionHasRangedSlot : Conditional
	{
		// Token: 0x06000F96 RID: 3990 RVA: 0x00081EFC File Offset: 0x000800FC
		public override void OnAwake()
		{
			base.OnAwake();
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x00081F04 File Offset: 0x00080104
		public override TaskStatus OnUpdate()
		{
			return TaskStatus.Success;
		}
	}
}
