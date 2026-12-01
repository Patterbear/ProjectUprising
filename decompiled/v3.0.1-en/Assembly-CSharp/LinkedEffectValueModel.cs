using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200054D RID: 1357
[Serializable]
public class LinkedEffectValueModel : IReferencedValueModel
{
	// Token: 0x06002B42 RID: 11074 RVA: 0x000FD5B8 File Offset: 0x000FB7B8
	public LinkedEffectValueModel(string formula)
	{
		this.SetFormula(formula);
	}

	// Token: 0x170005FE RID: 1534
	// (get) Token: 0x06002B44 RID: 11076 RVA: 0x000FD6B0 File Offset: 0x000FB8B0
	public string Formula
	{
		get
		{
			return this._formula;
		}
	}

	// Token: 0x170005FF RID: 1535
	// (get) Token: 0x06002B45 RID: 11077 RVA: 0x000FD6B8 File Offset: 0x000FB8B8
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

	// Token: 0x17000600 RID: 1536
	// (get) Token: 0x06002B46 RID: 11078 RVA: 0x000FD6D4 File Offset: 0x000FB8D4
	public static HashSet<string> AllowedVariables
	{
		get
		{
			if (!LinkedEffectValueModel._didFillAllowedVariables)
			{
				LinkedEffectValueModel.FillAllowedVariables();
			}
			return LinkedEffectValueModel._allowedVariables;
		}
	}

	// Token: 0x06002B47 RID: 11079 RVA: 0x000FD6EC File Offset: 0x000FB8EC
	public static void FillAllowedVariables()
	{
		LinkedEffectValueModel._didFillAllowedVariables = true;
		foreach (object obj in Enum.GetValues(typeof(eStatType)))
		{
			eStatType eStatType = (eStatType)((int)obj);
			LinkedEffectValueModel._allowedVariables.Add("Stat_" + eStatType);
			LinkedEffectValueModel._allowedVariables.Add("TargetStat_" + eStatType);
		}
		foreach (object obj2 in Enum.GetValues(typeof(eResourceType)))
		{
			eResourceType eResourceType = (eResourceType)((int)obj2);
			LinkedEffectValueModel._allowedVariables.Add("Resource_" + eResourceType);
			LinkedEffectValueModel._allowedVariables.Add("TargetResource_" + eResourceType);
		}
	}

	// Token: 0x06002B48 RID: 11080 RVA: 0x000FD838 File Offset: 0x000FBA38
	public bool SetFormula(string formula)
	{
		this._formula = formula;
		return this.Compile();
	}

	// Token: 0x06002B49 RID: 11081 RVA: 0x000FD848 File Offset: 0x000FBA48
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

	// Token: 0x06002B4A RID: 11082 RVA: 0x000FD8C4 File Offset: 0x000FBAC4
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
			if (!LinkedEffectValueModel.AllowedVariables.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002B4B RID: 11083 RVA: 0x000FD928 File Offset: 0x000FBB28
	public LinkedEffectValue CreateValue()
	{
		return new LinkedEffectValue(this);
	}

	// Token: 0x06002B4C RID: 11084 RVA: 0x000FD930 File Offset: 0x000FBB30
	public LinkedEffectValue CreateValue(GameObject owner, Effect effect)
	{
		return new LinkedEffectValue(this, effect, owner);
	}

	// Token: 0x06002B4D RID: 11085 RVA: 0x000FD93C File Offset: 0x000FBB3C
	public LinkedEffectValue CreateValue(GameObject owner, EffectContext context, Effect effect)
	{
		return new LinkedEffectValue(this, effect, owner, context);
	}

	// Token: 0x06002B4E RID: 11086 RVA: 0x000FD948 File Offset: 0x000FBB48
	public override string ToString()
	{
		return this._formula;
	}

	// Token: 0x040034DB RID: 13531
	[SerializeField]
	private string _formula = string.Empty;

	// Token: 0x040034DC RID: 13532
	private EqCompiler _compiledExpression;

	// Token: 0x040034DD RID: 13533
	private static bool _didFillAllowedVariables;

	// Token: 0x040034DE RID: 13534
	private static HashSet<string> _allowedVariables = new HashSet<string>
	{
		"ResourcesUsed",
		"ChargeTimeNormalized",
		"ChargeTime",
		"ActualDuration",
		"ProcAmount",
		"AttackLength",
		"Range",
		"SecondaryRange",
		"DoTStacks",
		"CharacterRadius",
		"DungeonLevel",
		"CharacterLevel",
		"DungeonScalar",
		"DungeonScalarMetapower",
		"DungeonScalarDamage",
		"DungeonScalarHealth"
	};
}
