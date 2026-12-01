using System;
using System.Collections;

// Token: 0x020002FD RID: 765
public class CAbs : EqCompiler.CFunction
{
	// Token: 0x060011CB RID: 4555 RVA: 0x0004B6F4 File Offset: 0x000498F4
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CAbs cabs = new CAbs();
		cabs.SetValue(alValues);
		return cabs;
	}

	// Token: 0x060011CC RID: 4556 RVA: 0x0004B710 File Offset: 0x00049910
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x0004B724 File Offset: 0x00049924
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Abs(cvalue.GetValue());
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x0004B750 File Offset: 0x00049950
	public override string GetFunction()
	{
		return "abs";
	}

	// Token: 0x04000CB3 RID: 3251
	private ArrayList m_alValues;
}
