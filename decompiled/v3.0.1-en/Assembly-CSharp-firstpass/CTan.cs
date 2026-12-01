using System;
using System.Collections;

// Token: 0x0200030E RID: 782
public class CTan : EqCompiler.CFunction
{
	// Token: 0x06001220 RID: 4640 RVA: 0x0004BEB8 File Offset: 0x0004A0B8
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CTan ctan = new CTan();
		ctan.SetValue(alValues);
		return ctan;
	}

	// Token: 0x06001221 RID: 4641 RVA: 0x0004BED4 File Offset: 0x0004A0D4
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x06001222 RID: 4642 RVA: 0x0004BEE8 File Offset: 0x0004A0E8
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Tan(cvalue.GetValue());
	}

	// Token: 0x06001223 RID: 4643 RVA: 0x0004BF14 File Offset: 0x0004A114
	public override string GetFunction()
	{
		return "tan";
	}

	// Token: 0x04000CC4 RID: 3268
	private ArrayList m_alValues;
}
