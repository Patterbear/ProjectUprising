using System;

// Token: 0x02000379 RID: 889
public abstract class BaseCommand : ICommand
{
	// Token: 0x06001F87 RID: 8071
	public abstract void Execute(object body);

	// Token: 0x06001F88 RID: 8072 RVA: 0x000CAE38 File Offset: 0x000C9038
	~BaseCommand()
	{
	}
}
