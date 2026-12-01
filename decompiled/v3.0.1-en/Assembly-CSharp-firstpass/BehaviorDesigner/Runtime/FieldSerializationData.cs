using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000240 RID: 576
	[Serializable]
	public class FieldSerializationData
	{
		// Token: 0x040007C0 RID: 1984
		[SerializeField]
		public List<string> typeName = new List<string>();

		// Token: 0x040007C1 RID: 1985
		[SerializeField]
		public List<int> startIndex = new List<int>();

		// Token: 0x040007C2 RID: 1986
		[SerializeField]
		public List<int> dataPosition = new List<int>();

		// Token: 0x040007C3 RID: 1987
		[SerializeField]
		public List<UnityEngine.Object> unityObjects = new List<UnityEngine.Object>();

		// Token: 0x040007C4 RID: 1988
		[SerializeField]
		public List<byte> byteData = new List<byte>();

		// Token: 0x040007C5 RID: 1989
		public byte[] byteDataArray;
	}
}
