using System;
using EB.Replication;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000692 RID: 1682
[HutongGames.PlayMaker.Tooltip("Creates a Game Object over the network.")]
[ActionCategory("Fusion")]
public class FUSION_NetworkInstantiate : FsmStateAction
{
	// Token: 0x060033EF RID: 13295 RVA: 0x001266F4 File Offset: 0x001248F4
	public override void Awake()
	{
		if (Application.isPlaying)
		{
			Manager.RegisterPrefab(this.gameObject.Value);
		}
	}

	// Token: 0x060033F0 RID: 13296 RVA: 0x00126710 File Offset: 0x00124910
	public override void Reset()
	{
		this.gameObject = null;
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
	}

	// Token: 0x060033F1 RID: 13297 RVA: 0x0012675C File Offset: 0x0012495C
	public override void OnEnter()
	{
		GameObject value = this.gameObject.Value;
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
			GameObject value2 = (GameObject)Manager.Instantiate(value, a, Quaternion.Euler(euler), string.Empty);
			this.storeObject.Value = value2;
		}
		base.Finish();
	}

	// Token: 0x04003BF6 RID: 15350
	[RequiredField]
	[HutongGames.PlayMaker.Tooltip("GameObject to create. Usually a Prefab.")]
	public FsmGameObject gameObject;

	// Token: 0x04003BF7 RID: 15351
	[HutongGames.PlayMaker.Tooltip("Optional Spawn Point.")]
	public FsmGameObject spawnPoint;

	// Token: 0x04003BF8 RID: 15352
	[HutongGames.PlayMaker.Tooltip("Position. If a Spawn Point is defined, this is used as a local offset from the Spawn Point position.")]
	public FsmVector3 position;

	// Token: 0x04003BF9 RID: 15353
	[HutongGames.PlayMaker.Tooltip("Rotation. NOTE: Overrides the rotation of the Spawn Point.")]
	public FsmVector3 rotation;

	// Token: 0x04003BFA RID: 15354
	[UIHint(UIHint.Variable)]
	[HutongGames.PlayMaker.Tooltip("Optionally store the created object.")]
	public FsmGameObject storeObject;
}
