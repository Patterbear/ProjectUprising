using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200025E RID: 606
	[Serializable]
	public class SharedGameObjectList : SharedVariable
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x0002565C File Offset: 0x0002385C
		// (set) Token: 0x06000B0A RID: 2826 RVA: 0x00025664 File Offset: 0x00023864
		public List<GameObject> Value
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

		// Token: 0x06000B0B RID: 2827 RVA: 0x00025670 File Offset: 0x00023870
		public override object GetValue()
		{
			return this.mValue;
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x00025678 File Offset: 0x00023878
		public override void SetValue(object value)
		{
			this.mValue = (List<GameObject>)value;
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00025688 File Offset: 0x00023888
		public override string ToString()
		{
			return (this.mValue != null) ? (this.mValue.Count + " GameObjects") : "null";
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x000256BC File Offset: 0x000238BC
		public static implicit operator SharedGameObjectList(List<GameObject> value)
		{
			return new SharedGameObjectList
			{
				mValue = value
			};
		}

		// Token: 0x0400080C RID: 2060
		[SerializeField]
		private List<GameObject> mValue;
	}
}
