using System;
using System.Collections;

// Token: 0x02000301 RID: 769
public class CFloor : EqCompiler.CFunction
{
	// Token: 0x060011DF RID: 4575 RVA: 0x0004B8A4 File Offset: 0x00049AA4
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CFloor cfloor = new CFloor();
		cfloor.SetValue(alValues);
		return cfloor;
	}

	// Token: 0x060011E0 RID: 4576 RVA: 0x0004B8C0 File Offset: 0x00049AC0
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x060011E1 RID: 4577 RVA: 0x0004B8D4 File Offset: 0x00049AD4
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Floor(cvalue.GetValue());
	}

	// Token: 0x060011E2 RID: 4578 RVA: 0x0004B900 File Offset: 0x00049B00
	public override string GetFunction()
	{
		return "floor";
	}

	// Token: 0x04000CB7 RID: 3255
	private ArrayList m_alValues;
}
