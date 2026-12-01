using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200044E RID: 1102
[MenuItem(Path = "Variables/Prefab", VariableType = typeof(GameObject))]
public class SequenceVariable_Prefab : Variable
{
	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x06001ACA RID: 6858 RVA: 0x00073330 File Offset: 0x00071530
	// (set) Token: 0x06001ACB RID: 6859 RVA: 0x00073338 File Offset: 0x00071538
	public override object Value
	{
		get
		{
			return this.Prefab;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}

	// Token: 0x0400123E RID: 4670
	[EB.Sequence.Property]
	public GameObject Prefab;
}
