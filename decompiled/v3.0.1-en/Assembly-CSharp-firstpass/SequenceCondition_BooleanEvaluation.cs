using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000440 RID: 1088
[MenuItem(Path = "Conditions/Boolean Evaluation")]
public class SequenceCondition_BooleanEvaluation : Condition
{
	// Token: 0x06001AA0 RID: 6816 RVA: 0x00072860 File Offset: 0x00070A60
	public override void Init()
	{
		base.Init();
		this.Triggers = new Trigger[this.Input.Length];
		for (int i = 0; i < this.Triggers.Length; i++)
		{
			this.Triggers[i] = new Trigger();
		}
	}

	// Token: 0x06001AA1 RID: 6817 RVA: 0x000728AC File Offset: 0x00070AAC
	public void EvaluationExpression(string eval, Trigger trigger)
	{
		if (eval.Length == 0)
		{
			return;
		}
		string text = eval;
		for (int i = 0; i < this.Input.Length; i++)
		{
			Variable variable = this.Input[i] ?? Variable.Null;
			object value = variable.Value;
			if (value != null)
			{
				text = text.Replace(Node.kAlphabet.Substring(i, 1), value.ToString());
			}
		}
		bool flag = BooleanEvaluator.Evaluate(text);
		Debug.Log("SequenceCondition_BooleanEvaluation Result:" + flag, new object[0]);
		Debug.Log("SequenceCondition_BooleanEvaluation Evaluation:" + text, new object[0]);
		if (flag && trigger != null)
		{
			trigger.Invoke();
		}
	}

	// Token: 0x06001AA2 RID: 6818 RVA: 0x00072968 File Offset: 0x00070B68
	public override bool Update()
	{
		for (int i = 0; i < this.Evaluations.Length; i++)
		{
			this.EvaluationExpression(this.Evaluations[i], this.Triggers[i]);
		}
		return false;
	}

	// Token: 0x04001210 RID: 4624
	[Property]
	public int Inputs;

	// Token: 0x04001211 RID: 4625
	[Property]
	public string[] Evaluations = new string[0];

	// Token: 0x04001212 RID: 4626
	[Variable(ExpectedType = typeof(float), Show = false)]
	public Variable[] Input = new Variable[0];

	// Token: 0x04001213 RID: 4627
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];
}
