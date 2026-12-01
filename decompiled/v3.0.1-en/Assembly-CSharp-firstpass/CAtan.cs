using System;
using System.Collections;

// Token: 0x02000300 RID: 768
public class CAtan : EqCompiler.CFunction
{
	// Token: 0x060011DA RID: 4570 RVA: 0x0004B838 File Offset: 0x00049A38
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CAtan catan = new CAtan();
		catan.SetValue(alValues);
		return catan;
	}

	// Token: 0x060011DB RID: 4571 RVA: 0x0004B854 File Offset: 0x00049A54
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x060011DC RID: 4572 RVA: 0x0004B868 File Offset: 0x00049A68
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Atan(cvalue.GetValue());
	}

	// Token: 0x060011DD RID: 4573 RVA: 0x0004B894 File Offset: 0x00049A94
	public override string GetFunction()
	{
		return "atan";
	}

	// Token: 0x04000CB6 RID: 3254
	private ArrayList m_alValues;
}
