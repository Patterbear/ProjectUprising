using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000441 RID: 1089
[MenuItem(Path = "Conditions/Equality")]
public class SequenceCondition_Equality : Condition
{
	// Token: 0x06001AA4 RID: 6820 RVA: 0x00072A14 File Offset: 0x00070C14
	public override bool Update()
	{
		object value = this.A.Value;
		object value2 = this.B.Value;
		if (value != null && value2 != null)
		{
			float num = (float)value;
			float num2 = (float)value2;
			if (num == num2)
			{
				this.Check1.Invoke();
			}
			if (num > num2)
			{
				this.Check2.Invoke();
			}
			if (num < num2)
			{
				this.Check3.Invoke();
			}
			if (num >= num2)
			{
				this.Check4.Invoke();
			}
			if (num <= num2)
			{
				this.Check5.Invoke();
			}
			if (num != num2)
			{
				this.Check6.Invoke();
			}
		}
		else
		{
			Debug.Log("Equality test failed, item A or B is null - Parent:" + base.Parent.name, new object[0]);
		}
		return this.CheckAllTheTime;
	}

	// Token: 0x04001214 RID: 4628
	[Variable(ExpectedType = typeof(float))]
	public Variable A = Variable.Null;

	// Token: 0x04001215 RID: 4629
	[Variable(ExpectedType = typeof(float))]
	public Variable B = Variable.Null;

	// Token: 0x04001216 RID: 4630
	[Property]
	public bool CheckAllTheTime;

	// Token: 0x04001217 RID: 4631
	[Trigger(EditorName = "A == B")]
	public Trigger Check1 = new Trigger();

	// Token: 0x04001218 RID: 4632
	[Trigger(EditorName = "A > B")]
	public Trigger Check2 = new Trigger();

	// Token: 0x04001219 RID: 4633
	[Trigger(EditorName = "A < B")]
	public Trigger Check3 = new Trigger();

	// Token: 0x0400121A RID: 4634
	[Trigger(EditorName = "A >= B")]
	public Trigger Check4 = new Trigger();

	// Token: 0x0400121B RID: 4635
	[Trigger(EditorName = "A <= B")]
	public Trigger Check5 = new Trigger();

	// Token: 0x0400121C RID: 4636
	[Trigger(EditorName = "A != B")]
	public Trigger Check6 = new Trigger();
}
