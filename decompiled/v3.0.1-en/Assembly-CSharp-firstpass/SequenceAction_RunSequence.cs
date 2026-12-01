using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000438 RID: 1080
[MenuItem(Path = "Actions/Run Sequence")]
public class SequenceAction_RunSequence : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A87 RID: 6791 RVA: 0x00072058 File Offset: 0x00070258
	[Entry]
	public void RunSequence()
	{
		Assets.LoadAsync<GameObject>(this.path + this.sequenceName, SafeAction.Wrap<GameObject>(base.Parent, delegate(GameObject prefab)
		{
			if (prefab != null)
			{
				this.sequence = (UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity) as GameObject);
				this.sequence.name = prefab.name;
				if (GameObject.Find("Sequences") == null)
				{
					new GameObject("Sequences");
				}
				this.sequence.transform.parent = GameObject.Find("Sequences").transform;
				this.isRun = true;
				this.Started.Invoke();
				if (this.Sequence.IsNull)
				{
					return;
				}
				this.Sequence.Value = this.sequence;
			}
			else
			{
				EB.Debug.LogError("Unable to find sequence " + this.sequenceName + " in Prefab_Sequences", new object[0]);
			}
		}), true);
	}

	// Token: 0x06001A88 RID: 6792 RVA: 0x0007208C File Offset: 0x0007028C
	public override bool Update()
	{
		if (this.sequence == null && this.isRun)
		{
			this.Finished.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x040011E3 RID: 4579
	[EB.Sequence.Property]
	public string path = "Prefab_Sequences/";

	// Token: 0x040011E4 RID: 4580
	[EB.Sequence.Property(Hint = "Sequence", NonEditable = true)]
	public string sequenceName = string.Empty;

	// Token: 0x040011E5 RID: 4581
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;

	// Token: 0x040011E6 RID: 4582
	private GameObject sequence;

	// Token: 0x040011E7 RID: 4583
	private bool isRun;

	// Token: 0x040011E8 RID: 4584
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x040011E9 RID: 4585
	[Trigger]
	public Trigger Started = new Trigger();
}
