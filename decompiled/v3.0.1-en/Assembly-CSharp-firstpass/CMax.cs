using System;
using System.Collections;

// Token: 0x0200030A RID: 778
public class CMax : EqCompiler.CFunction
{
	// Token: 0x0600120C RID: 4620 RVA: 0x0004BC98 File Offset: 0x00049E98
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CMax cmax = new CMax();
		cmax.SetValue(alValues);
		return cmax;
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x0004BCB4 File Offset: 0x00049EB4
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 2, -1);
		this.m_alValues = alValues;
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x0004BCC8 File Offset: 0x00049EC8
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		double num = cvalue.GetValue();
		for (int i = 1; i < this.m_alValues.Count; i++)
		{
			cvalue = (EqCompiler.CValue)this.m_alValues[i];
			num = Math.Max(num, cvalue.GetValue());
		}
		return num;
	}

	// Token: 0x0600120F RID: 4623 RVA: 0x0004BD2C File Offset: 0x00049F2C
	public override string GetFunction()
	{
		return "max";
	}

	// Token: 0x04000CC0 RID: 3264
	private ArrayList m_alValues;
}
