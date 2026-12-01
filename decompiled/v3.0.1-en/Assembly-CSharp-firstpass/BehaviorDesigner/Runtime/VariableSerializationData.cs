using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000242 RID: 578
	[Serializable]
	public class VariableSerializationData
	{
		// Token: 0x040007CC RID: 1996
		[SerializeField]
		public List<int> variableStartIndex = new List<int>();

		// Token: 0x040007CD RID: 1997
		[SerializeField]
		public string JSONSerialization = string.Empty;

		// Token: 0x040007CE RID: 1998
		[SerializeField]
		public FieldSerializationData fieldSerializationData = new FieldSerializationData();
	}
}
