using System;
using System.IO;
using EB;
using UnityEngine;

// Token: 0x02000488 RID: 1160
[System.Serializable]
public class ResourcesReference
{
	// Token: 0x1700052A RID: 1322
	// (get) Token: 0x06002575 RID: 9589 RVA: 0x000E1B9C File Offset: 0x000DFD9C
	// (set) Token: 0x06002576 RID: 9590 RVA: 0x000E1BA4 File Offset: 0x000DFDA4
	public static bool UnlockInPlayMode { get; set; }

	// Token: 0x1700052B RID: 1323
	// (get) Token: 0x06002577 RID: 9591 RVA: 0x000E1BAC File Offset: 0x000DFDAC
	public string PathWithoutExtension
	{
		get
		{
			if (string.IsNullOrEmpty(this.fileName))
			{
				return string.Empty;
			}
			if (string.IsNullOrEmpty(Path.GetExtension(this.fileName)))
			{
				return this.fileName;
			}
			return this.fileName.Replace(Path.GetExtension(this.fileName), string.Empty);
		}
	}

	// Token: 0x1700052C RID: 1324
	// (get) Token: 0x06002578 RID: 9592 RVA: 0x000E1C08 File Offset: 0x000DFE08
	public string NameWithoutPathAndExtension
	{
		get
		{
			return Path.GetFileName(this.PathWithoutExtension);
		}
	}

	// Token: 0x06002579 RID: 9593 RVA: 0x000E1C18 File Offset: 0x000DFE18
	public void Preload()
	{
		UnityEngine.Object value = this.Value;
	}

	// Token: 0x1700052D RID: 1325
	// (get) Token: 0x0600257A RID: 9594 RVA: 0x000E1C2C File Offset: 0x000DFE2C
	public UnityEngine.Object Value
	{
		get
		{
			UnityEngine.Object @object = null;
			if (!string.IsNullOrEmpty(this.fileName))
			{
				string text = this.PathWithoutExtension;
				if (text.StartsWith("Assets/"))
				{
					text = text.Substring("Assets/".Length);
				}
				if (this._type == null)
				{
					@object = Assets.Load(text);
				}
				else
				{
					@object = Assets.Load(text, this._type);
				}
			}
			if (@object == null && !string.IsNullOrEmpty(this.fileName))
			{
				UnityEngine.Debug.LogErrorFormat("[ResourceRef] an asset wasn't found or loaded for :: {0}", new object[]
				{
					this.fileName
				});
			}
			return @object;
		}
	}

	// Token: 0x0600257B RID: 9595 RVA: 0x000E1CD0 File Offset: 0x000DFED0
	public GameObject LoadAsChild(GameObject parent)
	{
		return GameUtils.LoadChild(parent, this.PathWithoutExtension);
	}

	// Token: 0x0600257C RID: 9596 RVA: 0x000E1CE0 File Offset: 0x000DFEE0
	public T GetNextPooledInstance<T>() where T : UnityEngine.Object
	{
		string resourcePath = this.fileName.Replace(Path.GetExtension(this.fileName), string.Empty);
		return ObjectManager.instance.GetNext(resourcePath, Vector3.zero, Quaternion.identity, string.Empty) as T;
	}

	// Token: 0x0600257D RID: 9597 RVA: 0x000E1D30 File Offset: 0x000DFF30
	public void UnloadAsset()
	{
		if (!string.IsNullOrEmpty(this.fileName))
		{
			Assets.Unload(this.fileName);
		}
	}

	// Token: 0x0600257E RID: 9598 RVA: 0x000E1D50 File Offset: 0x000DFF50
	public UnityEngine.Object LoadByType(Type t)
	{
		this._type = t;
		return this.Value;
	}

	// Token: 0x0600257F RID: 9599 RVA: 0x000E1D60 File Offset: 0x000DFF60
	public override string ToString()
	{
		return this.fileName;
	}

	// Token: 0x04003099 RID: 12441
	public string fileName;

	// Token: 0x0400309A RID: 12442
	private UnityEngine.Object _reference;

	// Token: 0x0400309B RID: 12443
	private Type _type;
}
