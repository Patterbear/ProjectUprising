using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x020001C2 RID: 450
	public class ConditionIsRanged : Conditional
	{
		// Token: 0x06000FC2 RID: 4034 RVA: 0x0008293C File Offset: 0x00080B3C
		public override void OnAwake()
		{
			base.OnAwake();
			this._combatController = this.gameObject.GetComponent<CombatController>();
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x00082958 File Offset: 0x00080B58
		public override TaskStatus OnUpdate()
		{
			return (!this._combatController.IsRanged) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x04000C7F RID: 3199
		private CombatController _combatController;
	}
}
