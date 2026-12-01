using System;
using System.Collections;

// Token: 0x0200030C RID: 780
public class CSign : EqCompiler.CFunction
{
	// Token: 0x06001216 RID: 4630 RVA: 0x0004BDA8 File Offset: 0x00049FA8
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CSign csign = new CSign();
		csign.SetValue(alValues);
		return csign;
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x0004BDC4 File Offset: 0x00049FC4
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x0004BDD8 File Offset: 0x00049FD8
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return (double)Math.Sign(cvalue.GetValue());
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x0004BE04 File Offset: 0x0004A004
	public override string GetFunction()
	{
		return "sign";
	}

	// Token: 0x04000CC2 RID: 3266
	private ArrayList m_alValues;
}
