using System;
using UnityEngine;

// Token: 0x0200048B RID: 1163
[Serializable]
public class SceneReference
{
	// Token: 0x1700052E RID: 1326
	// (get) Token: 0x06002582 RID: 9602 RVA: 0x000E1D94 File Offset: 0x000DFF94
	// (set) Token: 0x06002583 RID: 9603 RVA: 0x000E1E04 File Offset: 0x000E0004
	public GameObject Value
	{
		get
		{
			if (this._cachedValue != null && this._cachedValue.Target != null)
			{
				return (GameObject)this._cachedValue.Target;
			}
			if (!string.IsNullOrEmpty(this.scenePath))
			{
				GameObject gameObject = GameObject.Find(this.scenePath);
				if (gameObject != null)
				{
					this._cachedValue = new WeakReference(gameObject);
					return gameObject;
				}
			}
			return null;
		}
		set
		{
			if (value == null)
			{
				this._cachedValue = null;
				this.scenePath = string.Empty;
			}
			else
			{
				this._cachedValue = new WeakReference(value);
				this.scenePath = HierarchyUtils.GetGameObjectPath(value, '/');
			}
		}
	}

	// Token: 0x040030A1 RID: 12449
	private WeakReference _cachedValue;

	// Token: 0x040030A2 RID: 12450
	[HideInInspector]
	[SerializeField]
	private string scenePath = string.Empty;
}
