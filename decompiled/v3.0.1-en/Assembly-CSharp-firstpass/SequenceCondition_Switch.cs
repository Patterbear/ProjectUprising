using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000444 RID: 1092
[MenuItem(Path = "Conditions/Switch")]
public class SequenceCondition_Switch : Condition
{
	// Token: 0x06001AAA RID: 6826 RVA: 0x00072D18 File Offset: 0x00070F18
	public override void Init()
	{
		base.Init();
		this.Triggers = new Trigger[this.TestValues.Length];
		for (int i = 0; i < this.Triggers.Length; i++)
		{
			this.Triggers[i] = new Trigger();
		}
	}

	// Token: 0x06001AAB RID: 6827 RVA: 0x00072D64 File Offset: 0x00070F64
	public override bool Update()
	{
		string b = this.Value.Value.ToString();
		for (int i = 0; i < this.TestValues.Length; i++)
		{
			if (this.TestValues[i] == b)
			{
				this.Triggers[i].Invoke();
				return false;
			}
		}
		this.Default.Invoke();
		return false;
	}

	// Token: 0x04001227 RID: 4647
	[Variable(ExpectedType = typeof(object))]
	public Variable Value = Variable.Null;

	// Token: 0x04001228 RID: 4648
	[Property]
	public string[] TestValues = new string[0];

	// Token: 0x04001229 RID: 4649
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];

	// Token: 0x0400122A RID: 4650
	[Trigger(EditorName = "Default")]
	public Trigger Default = new Trigger();
}
