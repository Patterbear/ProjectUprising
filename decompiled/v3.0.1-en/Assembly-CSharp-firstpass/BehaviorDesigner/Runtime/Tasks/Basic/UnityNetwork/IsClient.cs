using System;
using UnityEngine.Networking;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityNetwork
{
	// Token: 0x02000107 RID: 263
	public class IsClient : Conditional
	{
		// Token: 0x06000503 RID: 1283 RVA: 0x00010B44 File Offset: 0x0000ED44
		public override TaskStatus OnUpdate()
		{
			return (!NetworkClient.active) ? TaskStatus.Failure : TaskStatus.Success;
		}
	}
}
