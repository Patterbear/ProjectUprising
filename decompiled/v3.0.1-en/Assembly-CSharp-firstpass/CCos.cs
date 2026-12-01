using System;
using System.Collections;

// Token: 0x02000307 RID: 775
public class CCos : EqCompiler.CFunction
{
	// Token: 0x060011FD RID: 4605 RVA: 0x0004BB1C File Offset: 0x00049D1C
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CCos ccos = new CCos();
		ccos.SetValue(alValues);
		return ccos;
	}

	// Token: 0x060011FE RID: 4606 RVA: 0x0004BB38 File Offset: 0x00049D38
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x0004BB4C File Offset: 0x00049D4C
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Cos(cvalue.GetValue());
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x0004BB78 File Offset: 0x00049D78
	public override string GetFunction()
	{
		return "cos";
	}

	// Token: 0x04000CBD RID: 3261
	private ArrayList m_alValues;
}
