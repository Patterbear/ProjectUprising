using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000435 RID: 1077
[MenuItem(Path = "Actions/Print")]
public class SequenceAction_Print : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A7E RID: 6782 RVA: 0x00071E34 File Offset: 0x00070034
	[Entry]
	public void Test2()
	{
		this.Activate();
	}

	// Token: 0x06001A7F RID: 6783 RVA: 0x00071E40 File Offset: 0x00070040
	[Entry]
	public void Print()
	{
		Debug.Log(this.Message, new object[0]);
		this.Finished.Invoke();
	}

	// Token: 0x040011D8 RID: 4568
	[Property]
	public string Message = string.Empty;

	// Token: 0x040011D9 RID: 4569
	[Property]
	public int Test = 1;

	// Token: 0x040011DA RID: 4570
	[Variable(ExpectedType = typeof(float))]
	public Variable V = Variable.Null;

	// Token: 0x040011DB RID: 4571
	[Trigger]
	public Trigger Finished = new Trigger();
}
