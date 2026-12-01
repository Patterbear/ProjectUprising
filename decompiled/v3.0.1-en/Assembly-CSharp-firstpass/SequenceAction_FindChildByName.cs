using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200042E RID: 1070
[MenuItem(Path = "Actions/Find Child By Name")]
public class SequenceAction_FindChildByName : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A67 RID: 6759 RVA: 0x000716EC File Offset: 0x0006F8EC
	[Entry]
	public void In()
	{
		GameObject value = this.Parent.GetValue<GameObject>();
		if (value != null)
		{
			this.Child.Value = Util.GetObjectExactMatch(this.Parent.GetValue<GameObject>(), this.Name);
		}
		this.Out.Invoke();
	}

	// Token: 0x040011B7 RID: 4535
	[Variable(ExpectedType = typeof(GameObject))]
	public new Variable Parent = new Variable();

	// Token: 0x040011B8 RID: 4536
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Child = new Variable();

	// Token: 0x040011B9 RID: 4537
	[EB.Sequence.Property]
	public string Name = string.Empty;

	// Token: 0x040011BA RID: 4538
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
