using System;
using System.Collections;

// Token: 0x02000303 RID: 771
public class CExp : EqCompiler.CFunction
{
	// Token: 0x060011E9 RID: 4585 RVA: 0x0004B97C File Offset: 0x00049B7C
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CExp cexp = new CExp();
		cexp.SetValue(alValues);
		return cexp;
	}

	// Token: 0x060011EA RID: 4586 RVA: 0x0004B998 File Offset: 0x00049B98
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x0004B9AC File Offset: 0x00049BAC
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Exp(cvalue.GetValue());
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x0004B9D8 File Offset: 0x00049BD8
	public override string GetFunction()
	{
		return "exp";
	}

	// Token: 0x04000CB9 RID: 3257
	private ArrayList m_alValues;
}
