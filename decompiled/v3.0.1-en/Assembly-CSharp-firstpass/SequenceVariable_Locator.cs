using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200044C RID: 1100
[MenuItem(Path = "Variables/Locator", VariableType = typeof(GameObject))]
public class SequenceVariable_Locator : Variable
{
	// Token: 0x170002F0 RID: 752
	// (get) Token: 0x06001ABF RID: 6847 RVA: 0x00073148 File Offset: 0x00071348
	// (set) Token: 0x06001AC0 RID: 6848 RVA: 0x00073158 File Offset: 0x00071358
	public override object Value
	{
		get
		{
			return GameObject.Find(this.LocatorName);
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}

	// Token: 0x04001239 RID: 4665
	[EB.Sequence.Property(Hint = "Scene")]
	public string targetScene = string.Empty;

	// Token: 0x0400123A RID: 4666
	[EB.Sequence.Property(Description = "Locator Name", Hint = "Locator")]
	public string LocatorName = string.Empty;
}
