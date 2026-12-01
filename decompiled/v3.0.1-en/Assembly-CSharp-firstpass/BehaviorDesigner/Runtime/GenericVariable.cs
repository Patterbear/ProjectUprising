using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200025F RID: 607
	[Serializable]
	public class GenericVariable
	{
		// Token: 0x0400080D RID: 2061
		[SerializeField]
		public string type = "SharedString";

		// Token: 0x0400080E RID: 2062
		[SerializeField]
		public SharedVariable value;
	}
}
