using System;
using System.Collections;

// Token: 0x02000305 RID: 773
public class CSinh : EqCompiler.CFunction
{
	// Token: 0x060011F3 RID: 4595 RVA: 0x0004BA44 File Offset: 0x00049C44
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CSinh csinh = new CSinh();
		csinh.SetValue(alValues);
		return csinh;
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x0004BA60 File Offset: 0x00049C60
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x060011F5 RID: 4597 RVA: 0x0004BA74 File Offset: 0x00049C74
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Sinh(cvalue.GetValue());
	}

	// Token: 0x060011F6 RID: 4598 RVA: 0x0004BAA0 File Offset: 0x00049CA0
	public override string GetFunction()
	{
		return "sinh";
	}

	// Token: 0x04000CBB RID: 3259
	private ArrayList m_alValues;
}
