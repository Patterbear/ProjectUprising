using System;
using System.Collections;

// Token: 0x02000306 RID: 774
public class CSqrt : EqCompiler.CFunction
{
	// Token: 0x060011F8 RID: 4600 RVA: 0x0004BAB0 File Offset: 0x00049CB0
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CSqrt csqrt = new CSqrt();
		csqrt.SetValue(alValues);
		return csqrt;
	}

	// Token: 0x060011F9 RID: 4601 RVA: 0x0004BACC File Offset: 0x00049CCC
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x060011FA RID: 4602 RVA: 0x0004BAE0 File Offset: 0x00049CE0
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Sqrt(cvalue.GetValue());
	}

	// Token: 0x060011FB RID: 4603 RVA: 0x0004BB0C File Offset: 0x00049D0C
	public override string GetFunction()
	{
		return "sqrt";
	}

	// Token: 0x04000CBC RID: 3260
	private ArrayList m_alValues;
}
