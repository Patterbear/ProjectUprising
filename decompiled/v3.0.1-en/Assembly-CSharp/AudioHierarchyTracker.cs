using System;
using UnityEngine;

// Token: 0x02000216 RID: 534
public class AudioHierarchyTracker : MonoBehaviour
{
	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x06001260 RID: 4704 RVA: 0x0008C760 File Offset: 0x0008A960
	// (set) Token: 0x06001261 RID: 4705 RVA: 0x0008C768 File Offset: 0x0008A968
	public HierarchyHelper.DynamicPrefabData Source
	{
		get
		{
			return this._source;
		}
		set
		{
			this._source = value;
			this.AudioHierarchyHelperNickname = ((this._source == null) ? "null" : this._source.nickname);
		}
	}

	// Token: 0x04000E44 RID: 3652
	private HierarchyHelper.DynamicPrefabData _source;

	// Token: 0x04000E45 RID: 3653
	public string AudioHierarchyHelperNickname = string.Empty;
}
