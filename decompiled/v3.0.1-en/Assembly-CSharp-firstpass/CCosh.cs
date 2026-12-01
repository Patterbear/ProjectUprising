using System;
using System.Collections;

// Token: 0x02000308 RID: 776
public class CCosh : EqCompiler.CFunction
{
	// Token: 0x06001202 RID: 4610 RVA: 0x0004BB88 File Offset: 0x00049D88
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CCosh ccosh = new CCosh();
		ccosh.SetValue(alValues);
		return ccosh;
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x0004BBA4 File Offset: 0x00049DA4
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x0004BBB8 File Offset: 0x00049DB8
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Cosh(cvalue.GetValue());
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x0004BBE4 File Offset: 0x00049DE4
	public override string GetFunction()
	{
		return "cosh";
	}

	// Token: 0x04000CBE RID: 3262
	private ArrayList m_alValues;
}
