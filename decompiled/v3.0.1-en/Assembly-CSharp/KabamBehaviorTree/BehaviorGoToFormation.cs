using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001A1 RID: 417
	public class BehaviorGoToFormation : BehaviorMoveTo
	{
		// Token: 0x06000F4C RID: 3916 RVA: 0x00080AC4 File Offset: 0x0007ECC4
		public override void OnStart()
		{
			base.OnStart();
			if (this.m_sharedFormationDestination.Value != null)
			{
				this._hasValidPos = true;
				base.MoveToPosition(this.m_sharedFormationDestination.Value.Value);
			}
			else
			{
				this._hasValidPos = false;
			}
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00080B1C File Offset: 0x0007ED1C
		public override TaskStatus OnUpdate()
		{
			TaskStatus result = base.OnUpdate();
			if (!this._hasValidPos)
			{
				return TaskStatus.Failure;
			}
			return result;
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x00080B40 File Offset: 0x0007ED40
		public override void OnEnd()
		{
			base.OnEnd();
			this.m_sharedFormationDestination.Value = null;
		}

		// Token: 0x04000C15 RID: 3093
		[SerializeField]
		private SharedNullableVector3 m_sharedFormationDestination;

		// Token: 0x04000C16 RID: 3094
		private bool _hasValidPos;
	}
}
