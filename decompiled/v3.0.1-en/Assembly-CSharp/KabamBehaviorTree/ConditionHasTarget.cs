using System;
using BehaviorDesigner.Runtime.Tasks;

namespace KabamBehaviorTree
{
	// Token: 0x020001B7 RID: 439
	public class ConditionHasTarget : Conditional
	{
		// Token: 0x06000F9D RID: 3997 RVA: 0x00082018 File Offset: 0x00080218
		public override void OnAwake()
		{
			base.OnAwake();
			this._targeting = this.gameObject.GetComponent<CharacterTargetingComponent>();
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x00082034 File Offset: 0x00080234
		public override TaskStatus OnUpdate()
		{
			return (!(this._targeting.AttackTarget != null)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x04000C68 RID: 3176
		private CharacterTargetingComponent _targeting;
	}
}
