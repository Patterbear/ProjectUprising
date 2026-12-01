using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200025D RID: 605
	[Serializable]
	public class SharedGameObject : SharedVariable
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x000255C4 File Offset: 0x000237C4
		// (set) Token: 0x06000B03 RID: 2819 RVA: 0x000255CC File Offset: 0x000237CC
		public GameObject Value
		{
			get
			{
				return this.mValue;
			}
			set
			{
				if (this.mValue != value)
				{
					base.ValueChanged();
				}
				this.mValue = value;
			}
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x000255EC File Offset: 0x000237EC
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x000255F4 File Offset: 0x000237F4
		public override void SetValue(object value)
		{
			this.mValue = (GameObject)value;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00025604 File Offset: 0x00023804
		public override string ToString()
		{
			return (!(this.mValue == null)) ? this.mValue.name : "null";
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00025638 File Offset: 0x00023838
		public static implicit operator SharedGameObject(GameObject value)
		{
			return new SharedGameObject
			{
				mValue = value
			};
		}

		// Token: 0x0400080B RID: 2059
		[SerializeField]
		private GameObject mValue;
	}
}
