using System;
using System.Collections;

// Token: 0x02000304 RID: 772
public class CSin : EqCompiler.CFunction
{
	// Token: 0x060011EE RID: 4590 RVA: 0x0004B9E8 File Offset: 0x00049BE8
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CSin csin = new CSin();
		csin.SetValue(alValues);
		return csin;
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x0004BA04 File Offset: 0x00049C04
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_oValue = (EqCompiler.CValue)alValues[0];
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x0004BA20 File Offset: 0x00049C20
	public override double GetValue()
	{
		return Math.Sin(this.m_oValue.GetValue());
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x0004BA34 File Offset: 0x00049C34
	public override string GetFunction()
	{
		return "sin";
	}

	// Token: 0x04000CBA RID: 3258
	private EqCompiler.CValue m_oValue;
}
