using System;

// Token: 0x0200090B RID: 2315
[Serializable]
public class StatModifierModel
{
	// Token: 0x06004609 RID: 17929 RVA: 0x00168C94 File Offset: 0x00166E94
	public StatModifierModel DeepCopy()
	{
		return new StatModifierModel
		{
			affectedStat = this.affectedStat,
			combinationType = this.combinationType,
			parameter = this.parameter,
			amount = this.amount,
			amountFormula = new GenericFormulaValueModel(this.amountFormula.Formula),
			itemModifier = this.itemModifier
		};
	}

	// Token: 0x04004B20 RID: 19232
	public eStatType affectedStat;

	// Token: 0x04004B21 RID: 19233
	public StatModifier.eCombinationType combinationType;

	// Token: 0x04004B22 RID: 19234
	public int parameter;

	// Token: 0x04004B23 RID: 19235
	public float amount;

	// Token: 0x04004B24 RID: 19236
	public GenericFormulaValueModel amountFormula;

	// Token: 0x04004B25 RID: 19237
	public bool itemModifier;

	// Token: 0x04004B26 RID: 19238
	public bool hideInUI;
}
