using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000241 RID: 577
	[Serializable]
	public class TaskSerializationData
	{
		// Token: 0x040007C6 RID: 1990
		[SerializeField]
		public List<string> types = new List<string>();

		// Token: 0x040007C7 RID: 1991
		[SerializeField]
		public List<int> parentIndex = new List<int>();

		// Token: 0x040007C8 RID: 1992
		[SerializeField]
		public List<int> startIndex = new List<int>();

		// Token: 0x040007C9 RID: 1993
		[SerializeField]
		public List<int> variableStartIndex = new List<int>();

		// Token: 0x040007CA RID: 1994
		[SerializeField]
		public string JSONSerialization = string.Empty;

		// Token: 0x040007CB RID: 1995
		[SerializeField]
		public FieldSerializationData fieldSerializationData = new FieldSerializationData();
	}
}
