using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000269 RID: 617
	[Serializable]
	public class SharedTransformList : SharedVariable
	{
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x00025B7C File Offset: 0x00023D7C
		// (set) Token: 0x06000B51 RID: 2897 RVA: 0x00025B84 File Offset: 0x00023D84
		public List<Transform> Value
		{
			get
			{
				return this.mValue;
			}
			set
			{
				this.mValue = value;
			}
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x00025B90 File Offset: 0x00023D90
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00025B98 File Offset: 0x00023D98
		public override void SetValue(object value)
		{
			this.mValue = (List<Transform>)value;
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x00025BA8 File Offset: 0x00023DA8
		public override string ToString()
		{
			return (this.mValue != null) ? (this.mValue.Count + " Transforms") : "null";
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00025BDC File Offset: 0x00023DDC
		public static implicit operator SharedTransformList(List<Transform> value)
		{
			return new SharedTransformList
			{
				mValue = value
			};
		}

		// Token: 0x04000818 RID: 2072
		[SerializeField]
		private List<Transform> mValue;
	}
}
