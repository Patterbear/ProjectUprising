using System;
using System.Collections;

// Token: 0x0200030F RID: 783
public class CLog : EqCompiler.CFunction
{
	// Token: 0x06001225 RID: 4645 RVA: 0x0004BF24 File Offset: 0x0004A124
	public override EqCompiler.CFunction CreateInstance(ArrayList alValues)
	{
		CLog clog = new CLog();
		clog.SetValue(alValues);
		return clog;
	}

	// Token: 0x06001226 RID: 4646 RVA: 0x0004BF40 File Offset: 0x0004A140
	public override void SetValue(ArrayList alValues)
	{
		base.CheckParms(alValues, 1);
		this.m_alValues = alValues;
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x0004BF54 File Offset: 0x0004A154
	public override double GetValue()
	{
		EqCompiler.CValue cvalue = (EqCompiler.CValue)this.m_alValues[0];
		return Math.Log(cvalue.GetValue());
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x0004BF80 File Offset: 0x0004A180
	public override string GetFunction()
	{
		return "log";
	}

	// Token: 0x04000CC5 RID: 3269
	private ArrayList m_alValues;
}
