using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001F7 RID: 503
[System.Serializable]
public class AnimationMetadataCatalog : ScriptableObject
{
	// Token: 0x1700026B RID: 619
	// (get) Token: 0x06001146 RID: 4422 RVA: 0x00087E68 File Offset: 0x00086068
	public static AnimationMetadataCatalog Instance
	{
		get
		{
			if (AnimationMetadataCatalog._instance == null)
			{
				AnimationMetadataCatalog._instance = FusionLoader.Load<AnimationMetadataCatalog>("Bundles/DataModels/AnimationMetadata", eFileExtension.ASSET);
			}
			return AnimationMetadataCatalog._instance;
		}
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x00087E90 File Offset: 0x00086090
	public AnimationMetadata GetAnimationMetadata(string name)
	{
		if (this._metadataDictionary == null)
		{
			this.RebuildDictionary();
		}
		if (this._metadataDictionary.ContainsKey(name))
		{
			return this._metadataDictionary[name];
		}
		return null;
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x00087ED0 File Offset: 0x000860D0
	public void AddMetadata(AnimationMetadata metadata)
	{
		bool flag = false;
		for (int i = 0; i < this._allMetadata.Count; i++)
		{
			if (this._allMetadata[i].name == metadata.name)
			{
				this._allMetadata[i] = metadata;
				flag = true;
			}
		}
		if (!flag)
		{
			this._allMetadata.Add(metadata);
		}
	}

	// Token: 0x06001149 RID: 4425 RVA: 0x00087F40 File Offset: 0x00086140
	public void ClearMetadata()
	{
		this._allMetadata.Clear();
		this._metadataDictionary = null;
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x00087F54 File Offset: 0x00086154
	private void RebuildDictionary()
	{
		this._metadataDictionary = new Dictionary<string, AnimationMetadata>();
		foreach (AnimationMetadata animationMetadata in this._allMetadata)
		{
			if (!this._metadataDictionary.ContainsKey(animationMetadata.name))
			{
				this._metadataDictionary.Add(animationMetadata.name, animationMetadata);
			}
		}
	}

	// Token: 0x04000DB5 RID: 3509
	[SerializeField]
	private List<AnimationMetadata> _allMetadata = new List<AnimationMetadata>();

	// Token: 0x04000DB6 RID: 3510
	private Dictionary<string, AnimationMetadata> _metadataDictionary;

	// Token: 0x04000DB7 RID: 3511
	private static AnimationMetadataCatalog _instance;
}
