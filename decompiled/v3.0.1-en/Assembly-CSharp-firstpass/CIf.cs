using System;
using System.Collections;

// Token: 0x02000309 RID: 777
public class CIf : EqCompiler.CFunction
{
	// Token: 0x06001207 RID: 4615 RVA: 0x0004BBF4 File Offset: 0x00049DF4
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CIf cif = new CIf();
		cif.SetValue(alValues);
		return cif;
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x0004BC10 File Offset: 0x00049E10
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 3);
		this.m_alValues = alValues;
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x0004BC24 File Offset: 0x00049E24
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		EqCompiler.CValue cvalue2 = (EqCompiler.CValue)this.m_alValues[1];
		EqCompiler.CValue cvalue3 = (EqCompiler.CValue)this.m_alValues[2];
		if (cvalue.GetValue() != 0.0)
		{
			return cvalue2.GetValue();
		}
		return cvalue3.GetValue();
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x0004BC88 File Offset: 0x00049E88
	public override string GetFunction()
	{
		return "if";
	}

	// Token: 0x04000CBF RID: 3263
	private ArrayList m_alValues;
}
