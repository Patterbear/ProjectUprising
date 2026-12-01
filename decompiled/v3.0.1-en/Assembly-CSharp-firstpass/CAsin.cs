using System;
using System.Collections;

// Token: 0x020002FF RID: 767
public class CAsin : EqCompiler.CFunction
{
	// Token: 0x060011D5 RID: 4565 RVA: 0x0004B7CC File Offset: 0x000499CC
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CAsin casin = new CAsin();
		casin.SetValue(alValues);
		return casin;
	}

	// Token: 0x060011D6 RID: 4566 RVA: 0x0004B7E8 File Offset: 0x000499E8
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x060011D7 RID: 4567 RVA: 0x0004B7FC File Offset: 0x000499FC
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Asin(cvalue.GetValue());
	}

	// Token: 0x060011D8 RID: 4568 RVA: 0x0004B828 File Offset: 0x00049A28
	public override string GetFunction()
	{
		return "asin";
	}

	// Token: 0x04000CB5 RID: 3253
	private ArrayList m_alValues;
}
