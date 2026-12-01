using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200044A RID: 1098
[MenuItem(Path = "Variables/GameObject", VariableType = typeof(GameObject))]
public class SequenceVariable_GameObject : Variable
{
	// Token: 0x170002EE RID: 750
	// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x00073044 File Offset: 0x00071244
	// (set) Token: 0x06001ABA RID: 6842 RVA: 0x0007304C File Offset: 0x0007124C
	public override object Value
	{
		get
		{
			return this.GameObject;
		}
		set
		{
			this.GameObject = (value as GameObject);
			base.ValueChanged();
		}
	}

	// Token: 0x04001237 RID: 4663
	private GameObject GameObject;
}
