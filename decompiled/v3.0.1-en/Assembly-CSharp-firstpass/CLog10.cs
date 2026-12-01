using System;
using System.Collections;

// Token: 0x02000310 RID: 784
public class CLog10 : EqCompiler.CFunction
{
	// Token: 0x0600122A RID: 4650 RVA: 0x0004BF90 File Offset: 0x0004A190
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CLog10 clog = new CLog10();
		clog.SetValue(alValues);
		return clog;
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x0004BFAC File Offset: 0x0004A1AC
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x0004BFC0 File Offset: 0x0004A1C0
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Log10(cvalue.GetValue());
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x0004BFEC File Offset: 0x0004A1EC
	public override string GetFunction()
	{
		return "log10";
	}

	// Token: 0x04000CC6 RID: 3270
	private ArrayList m_alValues;
}
