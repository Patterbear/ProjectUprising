using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200043C RID: 1084
[MenuItem(Path = "Actions/Set Value")]
public class SequenceAction_SetValue : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A92 RID: 6802 RVA: 0x00072458 File Offset: 0x00070658
	[Entry]
	public void Set()
	{
		this.Target.Value = (float)this.value;
		this.Finished.Invoke();
	}

	// Token: 0x040011F8 RID: 4600
	[Property]
	public int value;

	// Token: 0x040011F9 RID: 4601
	[Variable(ExpectedType = typeof(float))]
	public Variable Target = Variable.Null;

	// Token: 0x040011FA RID: 4602
	[Trigger]
	public Trigger Finished = new Trigger();
}
