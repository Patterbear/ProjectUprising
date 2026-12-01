using System;
using System.Collections;

// Token: 0x0200030D RID: 781
public class CMin : EqCompiler.CFunction
{
	// Token: 0x0600121B RID: 4635 RVA: 0x0004BE14 File Offset: 0x0004A014
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CMin cmin = new CMin();
		cmin.SetValue(alValues);
		return cmin;
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x0004BE30 File Offset: 0x0004A030
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 2, -1);
		this.m_alValues = alValues;
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x0004BE44 File Offset: 0x0004A044
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		double num = cvalue.GetValue();
		for (int i = 1; i < this.m_alValues.Count; i++)
		{
			cvalue = (EqCompiler.CValue)this.m_alValues[i];
			num = Math.Min(num, cvalue.GetValue());
		}
		return num;
	}

	// Token: 0x0600121E RID: 4638 RVA: 0x0004BEA8 File Offset: 0x0004A0A8
	public override string GetFunction()
	{
		return "min";
	}

	// Token: 0x04000CC3 RID: 3267
	private ArrayList m_alValues;
}
