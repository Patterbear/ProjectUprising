using System;

// Token: 0x020002FC RID: 764
public class CFunctionLibrary
{
	// Token: 0x060011C9 RID: 4553 RVA: 0x0004B5F8 File Offset: 0x000497F8
	public static void AddFunctions(EqCompiler eq)
	{
		eq.AddFunction(new CAbs());
		eq.AddFunction(new CAcos());
		eq.AddFunction(new CAsin());
		eq.AddFunction(new CAtan());
		eq.AddFunction(new CCeiling());
		eq.AddFunction(new CCos());
		eq.AddFunction(new CCosh());
		eq.AddFunction(new CExp());
		eq.AddFunction(new CFloor());
		eq.AddFunction(new CLog());
		eq.AddFunction(new CLog10());
		eq.AddFunction(new CMax());
		eq.AddFunction(new CMin());
		eq.AddFunction(new CRound());
		eq.AddFunction(new CSign());
		eq.AddFunction(new CSin());
		eq.AddFunction(new CSinh());
		eq.AddFunction(new CSqrt());
		eq.AddFunction(new CTan());
		eq.AddFunction(new CTanh());
		eq.AddFunction(new CIf());
	}
}
