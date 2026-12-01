using System;
using System.Collections;

// Token: 0x0200030B RID: 779
public class CRound : EqCompiler.CFunction
{
	// Token: 0x06001211 RID: 4625 RVA: 0x0004BD3C File Offset: 0x00049F3C
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CRound cround = new CRound();
		cround.SetValue(alValues);
		return cround;
	}

	// Token: 0x06001212 RID: 4626 RVA: 0x0004BD58 File Offset: 0x00049F58
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x0004BD6C File Offset: 0x00049F6C
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Round(cvalue.GetValue());
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x0004BD98 File Offset: 0x00049F98
	public override string GetFunction()
	{
		return "round";
	}

	// Token: 0x04000CC1 RID: 3265
	private ArrayList m_alValues;
}
