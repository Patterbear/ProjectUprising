using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000433 RID: 1075
[MenuItem(Path = "Actions/Modify Value")]
public class SequenceAction_ModifyValue : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A76 RID: 6774 RVA: 0x00071C70 File Offset: 0x0006FE70
	[Entry]
	public void Increment()
	{
		this.Modify(this.IncDecVal);
		this.Activate();
	}

	// Token: 0x06001A77 RID: 6775 RVA: 0x00071C88 File Offset: 0x0006FE88
	[Entry]
	public void Decrement()
	{
		this.Modify(-this.IncDecVal);
		this.Activate();
	}

	// Token: 0x06001A78 RID: 6776 RVA: 0x00071CA0 File Offset: 0x0006FEA0
	[Entry]
	public void Zero()
	{
		this.Value.Value = 0f;
		this.Activate();
	}

	// Token: 0x06001A79 RID: 6777 RVA: 0x00071CC0 File Offset: 0x0006FEC0
	public override bool Update()
	{
		this.Finished.Invoke();
		return false;
	}

	// Token: 0x06001A7A RID: 6778 RVA: 0x00071CD0 File Offset: 0x0006FED0
	private void Modify(float by)
	{
		float num = (float)this.Value.Value;
		Debug.Log("Original Value:" + num, new object[0]);
		num += by;
		this.Value.Value = num;
		Debug.Log("Modified Value:" + num, new object[0]);
	}

	// Token: 0x040011D2 RID: 4562
	[Variable(ExpectedType = typeof(float))]
	public Variable Value = Variable.Null;

	// Token: 0x040011D3 RID: 4563
	[Property]
	public float IncDecVal = 1f;

	// Token: 0x040011D4 RID: 4564
	[Trigger]
	public Trigger Finished = new Trigger();
}
