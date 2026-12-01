using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200043A RID: 1082
[MenuItem(Path = "Actions/Set Layer")]
public class SequenceAction_SetLayer : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A8D RID: 6797 RVA: 0x000722E8 File Offset: 0x000704E8
	public override void Init()
	{
		base.Init();
		if (!string.IsNullOrEmpty(this.Layer))
		{
			this._layer = LayerMask.NameToLayer(this.Layer);
		}
	}

	// Token: 0x06001A8E RID: 6798 RVA: 0x00072314 File Offset: 0x00070514
	[Entry]
	public void SetLayer()
	{
		GameObject[] objectList = Utils.GetObjectList<GameObject>(this.Target.Value);
		foreach (GameObject gameObject in objectList)
		{
			if (gameObject != null)
			{
				gameObject.layer = this._layer;
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x040011EE RID: 4590
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040011EF RID: 4591
	[EB.Sequence.Property]
	public string Layer = string.Empty;

	// Token: 0x040011F0 RID: 4592
	private int _layer;

	// Token: 0x040011F1 RID: 4593
	[Trigger]
	public Trigger Finished = new Trigger();
}
