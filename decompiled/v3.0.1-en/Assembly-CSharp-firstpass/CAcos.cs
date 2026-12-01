using System;
using System.Collections;

// Token: 0x020002FE RID: 766
public class CAcos : EqCompiler.CFunction
{
	// Token: 0x060011D0 RID: 4560 RVA: 0x0004B760 File Offset: 0x00049960
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CAcos cacos = new CAcos();
		cacos.SetValue(alValues);
		return cacos;
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x0004B77C File Offset: 0x0004997C
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x060011D2 RID: 4562 RVA: 0x0004B790 File Offset: 0x00049990
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Acos(cvalue.GetValue());
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x0004B7BC File Offset: 0x000499BC
	public override string GetFunction()
	{
		return "acos";
	}

	// Token: 0x04000CB4 RID: 3252
	private ArrayList m_alValues;
}
