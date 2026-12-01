using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x020001B2 RID: 434
	public class ConditionHasClosestBactaTank : Conditional
	{
		// Token: 0x06000F8A RID: 3978 RVA: 0x00081C70 File Offset: 0x0007FE70
		public override void OnAwake()
		{
			base.OnAwake();
			this._enemyController = this.gameObject.GetComponent<EnemyController>();
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00081C8C File Offset: 0x0007FE8C
		private GameObject GetClosestUnusedBactaTank()
		{
			Collider[] array = Physics.OverlapSphere(this._enemyController.transform.position, 30f, 1 << GameEngine.Instance.interactableLayer);
			GameObject gameObject = null;
			float num = float.MaxValue;
			for (int i = 0; i < array.Length; i++)
			{
				HealthRegenerationStation component = array[i].GetComponent<HealthRegenerationStation>();
				if (component != null && !component.disableInteraction)
				{
					float sqrMagnitude = (component.transform.position - this._enemyController.transform.position).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						gameObject = component.gameObject;
						num = sqrMagnitude;
					}
				}
			}
			if (gameObject != null)
			{
				this._sharedTargetPos.Value = new Vector3?(gameObject.transform.position);
				this._sharedTargetObj.Value = gameObject;
			}
			return gameObject;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00081D78 File Offset: 0x0007FF78
		public override TaskStatus OnUpdate()
		{
			if (this.GetClosestUnusedBactaTank() != null)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x04000C5F RID: 3167
		private EnemyController _enemyController;

		// Token: 0x04000C60 RID: 3168
		[SerializeField]
		private SharedNullableVector3 _sharedTargetPos;

		// Token: 0x04000C61 RID: 3169
		[SerializeField]
		private SharedGameObject _sharedTargetObj;
	}
}
