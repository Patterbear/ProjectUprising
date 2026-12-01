using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008F4 RID: 2292
[Serializable]
public class GenericFormulaValueModel : IReferencedValueModel
{
	// Token: 0x060044D8 RID: 17624 RVA: 0x00166850 File Offset: 0x00164A50
	public GenericFormulaValueModel(string formula)
	{
		this.SetFormula(formula);
	}

	// Token: 0x17000B3D RID: 2877
	// (get) Token: 0x060044D9 RID: 17625 RVA: 0x0016686C File Offset: 0x00164A6C
	public string Formula
	{
		get
		{
			return this._formula;
		}
	}

	// Token: 0x17000B3E RID: 2878
	// (get) Token: 0x060044DA RID: 17626 RVA: 0x00166874 File Offset: 0x00164A74
	// (set) Token: 0x060044DB RID: 17627 RVA: 0x0016687C File Offset: 0x00164A7C
	public HashSet<string> ValidVariables
	{
		get
		{
			return this._validVariables;
		}
		set
		{
			this._validVariables = value;
		}
	}

	// Token: 0x17000B3F RID: 2879
	// (get) Token: 0x060044DC RID: 17628 RVA: 0x00166888 File Offset: 0x00164A88
	public EqCompiler CompiledExpression
	{
		get
		{
			if (this._compiledExpression == null)
			{
				this.Compile();
			}
			return this._compiledExpression;
		}
	}

	// Token: 0x060044DD RID: 17629 RVA: 0x001668A4 File Offset: 0x00164AA4
	public bool SetFormula(string formula)
	{
		this._formula = formula;
		return this.Compile();
	}

	// Token: 0x060044DE RID: 17630 RVA: 0x001668B4 File Offset: 0x00164AB4
	public bool Compile()
	{
		this._compiledExpression = new EqCompiler(this._formula, true);
		bool result;
		try
		{
			this._compiledExpression.Compile();
			result = true;
		}
		catch (Exception)
		{
			this._compiledExpression = new EqCompiler("0", false);
			this._compiledExpression.Compile();
			result = false;
		}
		return result;
	}

	// Token: 0x060044DF RID: 17631 RVA: 0x00166930 File Offset: 0x00164B30
	public bool DoVariablesExist()
	{
		if (this.CompiledExpression == null)
		{
			return true;
		}
		if (this.CompiledExpression.GetVariableList() == null)
		{
			return true;
		}
		foreach (string item in this.CompiledExpression.GetVariableList())
		{
			if (!this._validVariables.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060044E0 RID: 17632 RVA: 0x00166994 File Offset: 0x00164B94
	public GenericFormulaValue CreateValue()
	{
		return new GenericFormulaValue(this);
	}

	// Token: 0x060044E1 RID: 17633 RVA: 0x0016699C File Offset: 0x00164B9C
	public GenericFormulaValue CreateValue(Dictionary<string, float> vars)
	{
		return new GenericFormulaValue(this, vars);
	}

	// Token: 0x060044E2 RID: 17634 RVA: 0x001669A8 File Offset: 0x00164BA8
	public LinkedEffectValue CreateLinkedEffectValue(GameObject owner, EffectContext context, Effect effect)
	{
		return new LinkedEffectValue(this, effect, owner, context);
	}

	// Token: 0x060044E3 RID: 17635 RVA: 0x001669B4 File Offset: 0x00164BB4
	public override string ToString()
	{
		return this._formula;
	}

	// Token: 0x04004A72 RID: 19058
	[SerializeField]
	private string _formula = "0";

	// Token: 0x04004A73 RID: 19059
	private HashSet<string> _validVariables;

	// Token: 0x04004A74 RID: 19060
	private EqCompiler _compiledExpression;
}
