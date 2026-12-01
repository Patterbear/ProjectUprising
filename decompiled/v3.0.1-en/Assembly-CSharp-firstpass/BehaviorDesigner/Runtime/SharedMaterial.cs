using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000262 RID: 610
	[Serializable]
	public class SharedMaterial : SharedVariable
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x000257EC File Offset: 0x000239EC
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x000257F4 File Offset: 0x000239F4
		public Material Value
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

		// Token: 0x06000B21 RID: 2849 RVA: 0x00025800 File Offset: 0x00023A00
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x00025808 File Offset: 0x00023A08
		public override void SetValue(object value)
		{
			this.mValue = (Material)value;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x00025818 File Offset: 0x00023A18
		public override string ToString()
		{
			return this.mValue.ToString();
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00025828 File Offset: 0x00023A28
		public static implicit operator SharedMaterial(Material value)
		{
			return new SharedMaterial
			{
				mValue = value
			};
		}

		// Token: 0x04000811 RID: 2065
		[SerializeField]
		private Material mValue;
	}
}
