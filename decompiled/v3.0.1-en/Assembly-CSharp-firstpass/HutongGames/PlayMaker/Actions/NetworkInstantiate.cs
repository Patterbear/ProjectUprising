using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000822 RID: 2082
	[Tooltip("Creates a Game Object on all clients in a network game.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkInstantiate : FsmStateAction
	{
		// Token: 0x0600371C RID: 14108 RVA: 0x000EA008 File Offset: 0x000E8208
		public override void Reset()
		{
			this.prefab = null;
			this.spawnPoint = null;
			this.position = new FsmVector3
			{
				UseVariable = true
			};
			this.rotation = new FsmVector3
			{
				UseVariable = true
			};
			this.storeObject = null;
			this.networkGroup = 0;
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x000EA060 File Offset: 0x000E8260
		public override void OnEnter()
		{
			GameObject value = this.prefab.Value;
			if (value != null)
			{
				Vector3 a = Vector3.zero;
				Vector3 euler = Vector3.up;
				if (this.spawnPoint.Value != null)
				{
					a = this.spawnPoint.Value.transform.position;
					if (!this.position.IsNone)
					{
						a += this.position.Value;
					}
					euler = (this.rotation.IsNone ? this.spawnPoint.Value.transform.eulerAngles : this.rotation.Value);
				}
				else
				{
					if (!this.position.IsNone)
					{
						a = this.position.Value;
					}
					if (!this.rotation.IsNone)
					{
						euler = this.rotation.Value;
					}
				}
				GameObject value2 = (GameObject)Network.Instantiate(value, a, Quaternion.Euler(euler), this.networkGroup.Value);
				this.storeObject.Value = value2;
			}
			base.Finish();
		}

		// Token: 0x040025B4 RID: 9652
		[Tooltip("The prefab will be instanted on all clients in the game.")]
		[RequiredField]
		public FsmGameObject prefab;

		// Token: 0x040025B5 RID: 9653
		[Tooltip("Optional Spawn Point.")]
		public FsmGameObject spawnPoint;

		// Token: 0x040025B6 RID: 9654
		[Tooltip("Spawn Position. If a Spawn Point is defined, this is used as a local offset from the Spawn Point position.")]
		public FsmVector3 position;

		// Token: 0x040025B7 RID: 9655
		[Tooltip("Spawn Rotation. NOTE: Overrides the rotation of the Spawn Point.")]
		public FsmVector3 rotation;

		// Token: 0x040025B8 RID: 9656
		[Tooltip("Optionally store the created object.")]
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeObject;

		// Token: 0x040025B9 RID: 9657
		[Tooltip("Usually 0. The group number allows you to group together network messages which allows you to filter them if so desired.")]
		public FsmInt networkGroup;
	}
}
