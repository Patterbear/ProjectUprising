using System;
using UnityEngine;

// Token: 0x0200037B RID: 891
public class TestCommand : BaseCommand
{
	// Token: 0x06001F8B RID: 8075 RVA: 0x000CAE78 File Offset: 0x000C9078
	public override void Execute(object body)
	{
		Debug.Log("TestCommand was executed");
	}
}
