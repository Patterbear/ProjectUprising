using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200043E RID: 1086
[MenuItem(Path = "Actions/Spawn")]
public class SequenceAction_Spawn : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A96 RID: 6806 RVA: 0x0007252C File Offset: 0x0007072C
	[Entry]
	public void Spawn()
	{
		GameObject prefab = this.GetPrefab();
		if (prefab == null)
		{
			EB.Debug.LogError(string.Concat(new object[]
			{
				"Invalid prefab on node ",
				base.Id,
				" parent: ",
				base.Parent.name
			}), new object[0]);
			return;
		}
		bool flag = this.locatorTarget != null && this.locatorTarget != string.Empty;
		GameObject gameObject = null;
		if (flag)
		{
			gameObject = GameObject.Find(this.locatorTarget);
			if (gameObject == null)
			{
				EB.Debug.Log("Creating new GameObject: " + this.locatorTarget, new object[0]);
				gameObject = new GameObject(this.locatorTarget);
			}
		}
		if (gameObject != null)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(prefab, gameObject.transform.position + new Vector3(this.X, this.Y, this.Z), gameObject.transform.rotation) as GameObject;
			gameObject2.hideFlags = HideFlags.DontSave;
			gameObject2.transform.parent = gameObject.transform;
			if (this._useXYZLocally)
			{
				gameObject2.transform.localPosition = new Vector3(this.X, this.Y, this.Z);
			}
			this.Spawned.Value = gameObject2;
		}
		else if (!flag)
		{
			GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(prefab);
			gameObject3.transform.localPosition = new Vector3(this.X, this.Y, this.Z);
			this.Spawned.Value = gameObject3;
		}
		else
		{
			EB.Debug.LogError("Cannot find a suitable locator for spawning Object " + prefab.name, new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x06001A97 RID: 6807 RVA: 0x00072700 File Offset: 0x00070900
	private GameObject GetPrefab()
	{
		return this.Prefab;
	}

	// Token: 0x04001201 RID: 4609
	[EB.Sequence.Property]
	public GameObject Prefab;

	// Token: 0x04001202 RID: 4610
	[EB.Sequence.Property]
	public string locatorTarget;

	// Token: 0x04001203 RID: 4611
	[EB.Sequence.Property]
	public float X;

	// Token: 0x04001204 RID: 4612
	[EB.Sequence.Property]
	public float Y;

	// Token: 0x04001205 RID: 4613
	[EB.Sequence.Property]
	public float Z;

	// Token: 0x04001206 RID: 4614
	[EB.Sequence.Property]
	public bool _useXYZLocally;

	// Token: 0x04001207 RID: 4615
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Spawned = Variable.Null;

	// Token: 0x04001208 RID: 4616
	[Trigger]
	public Trigger Finished = new Trigger();
}
