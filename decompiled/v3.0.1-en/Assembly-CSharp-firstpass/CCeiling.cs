using System;
using System.Collections;

// Token: 0x02000302 RID: 770
public class CCeiling : EqCompiler.CFunction
{
	// Token: 0x060011E4 RID: 4580 RVA: 0x0004B910 File Offset: 0x00049B10
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CCeiling cceiling = new CCeiling();
		cceiling.SetValue(alValues);
		return cceiling;
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x0004B92C File Offset: 0x00049B2C
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x060011E6 RID: 4582 RVA: 0x0004B940 File Offset: 0x00049B40
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Ceiling(cvalue.GetValue());
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x0004B96C File Offset: 0x00049B6C
	public override string GetFunction()
	{
		return "ceiling";
	}

	// Token: 0x04000CB8 RID: 3256
	private ArrayList m_alValues;
}
