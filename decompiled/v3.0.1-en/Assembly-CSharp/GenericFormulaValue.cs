using System;
using System.Collections.Generic;

// Token: 0x020008F3 RID: 2291
public class GenericFormulaValue : IReferencedValue<float>
{
	// Token: 0x060044D4 RID: 17620 RVA: 0x001667AC File Offset: 0x001649AC
	public GenericFormulaValue(GenericFormulaValueModel model)
	{
		this._model = model;
	}

	// Token: 0x060044D5 RID: 17621 RVA: 0x001667BC File Offset: 0x001649BC
	public GenericFormulaValue(GenericFormulaValueModel model, Dictionary<string, float> vars) : this(model)
	{
		this._variables = vars;
	}

	// Token: 0x17000B3C RID: 2876
	// (get) Token: 0x060044D6 RID: 17622 RVA: 0x001667CC File Offset: 0x001649CC
	public float Value
	{
		get
		{
			return this.GetValue();
		}
	}

	// Token: 0x060044D7 RID: 17623 RVA: 0x001667D4 File Offset: 0x001649D4
	private float GetValue()
	{
		EqCompiler compiledExpression = this._model.CompiledExpression;
		if (compiledExpression.GetVariableList() != null)
		{
			foreach (string text in compiledExpression.GetVariableList())
			{
				float num = 0f;
				if (this._variables.ContainsKey(text))
				{
					num = this._variables[text];
				}
				compiledExpression.SetVariable(text, (double)num);
			}
		}
		return (float)compiledExpression.Calculate();
	}

	// Token: 0x04004A70 RID: 19056
	private GenericFormulaValueModel _model;

	// Token: 0x04004A71 RID: 19057
	private Dictionary<string, float> _variables;
}
