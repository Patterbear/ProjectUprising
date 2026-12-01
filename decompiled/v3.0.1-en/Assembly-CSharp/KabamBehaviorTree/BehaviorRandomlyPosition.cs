using System;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001A7 RID: 423
	public class BehaviorRandomlyPosition : BehaviorMoveTo
	{
		// Token: 0x06000F65 RID: 3941 RVA: 0x00081030 File Offset: 0x0007F230
		public override void OnStart()
		{
			base.OnStart();
			Vector3 pos;
			if (AIUtils.GetBestRangedPositionWithinRequirements(this._enemyController, this._enemyController.Targeting.AttackTarget.transform.position, out pos, this._maxDistance, this._minDistance))
			{
				base.MoveToPosition(pos);
			}
		}

		// Token: 0x04000C2A RID: 3114
		[SerializeField]
		private float _maxDistance = 5f;

		// Token: 0x04000C2B RID: 3115
		[SerializeField]
		private float _minDistance = 2f;
	}
}
