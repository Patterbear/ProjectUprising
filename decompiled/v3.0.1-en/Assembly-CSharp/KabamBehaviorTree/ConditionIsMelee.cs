using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x020001BC RID: 444
	public class ConditionIsMelee : Conditional
	{
		// Token: 0x06000FAF RID: 4015 RVA: 0x00082368 File Offset: 0x00080568
		public override void OnAwake()
		{
			base.OnAwake();
			this._combatController = this.gameObject.GetComponent<CombatController>();
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00082384 File Offset: 0x00080584
		public override TaskStatus OnUpdate()
		{
			return (!this._combatController.IsRanged) ? TaskStatus.Success : TaskStatus.Failure;
		}

		// Token: 0x04000C73 RID: 3187
		private CombatController _combatController;
	}
}
