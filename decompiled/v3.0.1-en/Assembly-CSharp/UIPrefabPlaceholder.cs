using System;
using EB;
using UnityEngine;

// Token: 0x02000AFF RID: 2815
public class UIPrefabPlaceholder : MonoBehaviour
{
	// Token: 0x140000F3 RID: 243
	// (add) Token: 0x06005632 RID: 22066 RVA: 0x001BC380 File Offset: 0x001BA580
	// (remove) Token: 0x06005633 RID: 22067 RVA: 0x001BC39C File Offset: 0x001BA59C
	public event UIPrefabPlaceholder.OnLoadedEventHandler onLoaded;

	// Token: 0x06005634 RID: 22068 RVA: 0x001BC3B8 File Offset: 0x001BA5B8
	public void Awake()
	{
		this.GetGameObject();
	}

	// Token: 0x06005635 RID: 22069 RVA: 0x001BC3C4 File Offset: 0x001BA5C4
	public void OnDestroy()
	{
		Assets.Unload(this._prefabValue);
	}

	// Token: 0x06005636 RID: 22070 RVA: 0x001BC3D4 File Offset: 0x001BA5D4
	public GameObject GetGameObject()
	{
		if (this.prefab != null)
		{
			if (this._loadedGO == null)
			{
				this._prefabValue = (GameObject)this.prefab.Value;
				this._loadedGO = NGUITools.AddChild(base.gameObject, this._prefabValue);
				if (this.onLoaded != null)
				{
					this.onLoaded(this._loadedGO);
				}
			}
			return this._loadedGO;
		}
		return null;
	}

	// Token: 0x04005AFE RID: 23294
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference prefab;

	// Token: 0x04005AFF RID: 23295
	private GameObject _prefabValue;

	// Token: 0x04005B00 RID: 23296
	private GameObject _loadedGO;

	// Token: 0x02000BB1 RID: 2993
	// (Invoke) Token: 0x06005A00 RID: 23040
	public delegate void OnLoadedEventHandler(GameObject loadedGO);
}
