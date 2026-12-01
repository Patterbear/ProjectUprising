using System;
using System.Collections;

// Token: 0x02000311 RID: 785
public class CTanh : EqCompiler.CFunction
{
	// Token: 0x0600122F RID: 4655 RVA: 0x0004BFFC File Offset: 0x0004A1FC
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CTanh ctanh = new CTanh();
		ctanh.SetValue(alValues);
		return ctanh;
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x0004C018 File Offset: 0x0004A218
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x0004C02C File Offset: 0x0004A22C
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Tanh(cvalue.GetValue());
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x0004C058 File Offset: 0x0004A258
	public override string GetFunction()
	{
		return "tanh";
	}

	// Token: 0x04000CC7 RID: 3271
	private ArrayList m_alValues;
}
