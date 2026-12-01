using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200026A RID: 618
	public abstract class SharedVariable
	{
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x00025C00 File Offset: 0x00023E00
		// (set) Token: 0x06000B58 RID: 2904 RVA: 0x00025C08 File Offset: 0x00023E08
		public bool IsShared
		{
			get
			{
				return this.mIsShared;
			}
			set
			{
				this.mIsShared = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x00025C14 File Offset: 0x00023E14
		// (set) Token: 0x06000B5A RID: 2906 RVA: 0x00025C1C File Offset: 0x00023E1C
		public bool IsGlobal
		{
			get
			{
				return this.mIsGlobal;
			}
			set
			{
				this.mIsGlobal = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x00025C28 File Offset: 0x00023E28
		// (set) Token: 0x06000B5C RID: 2908 RVA: 0x00025C30 File Offset: 0x00023E30
		public string Name
		{
			get
			{
				return this.mName;
			}
			set
			{
				this.mName = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x00025C3C File Offset: 0x00023E3C
		// (set) Token: 0x06000B5E RID: 2910 RVA: 0x00025C44 File Offset: 0x00023E44
		public bool NetworkSync
		{
			get
			{
				return this.mNetworkSync;
			}
			set
			{
				this.mNetworkSync = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x00025C50 File Offset: 0x00023E50
		public bool IsNone
		{
			get
			{
				return this.mIsShared && string.IsNullOrEmpty(this.mName);
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00025C6C File Offset: 0x00023E6C
		public void ValueChanged()
		{
		}

		// Token: 0x06000B61 RID: 2913
		public abstract object GetValue();

		// Token: 0x06000B62 RID: 2914
		public abstract void SetValue(object value);

		// Token: 0x04000819 RID: 2073
		[SerializeField]
		private bool mIsShared;

		// Token: 0x0400081A RID: 2074
		[SerializeField]
		private bool mIsGlobal;

		// Token: 0x0400081B RID: 2075
		[SerializeField]
		private string mName;

		// Token: 0x0400081C RID: 2076
		[SerializeField]
		private bool mNetworkSync;
	}
}
