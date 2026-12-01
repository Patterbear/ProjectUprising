using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000AC9 RID: 2761
[Serializable]
public class GestureUIData
{
	// Token: 0x04005931 RID: 22833
	public string modalTitle = string.Empty;

	// Token: 0x04005932 RID: 22834
	public List<GestureUIData.ClassPrefabData> classPrefabs = new List<GestureUIData.ClassPrefabData>();

	// Token: 0x02000ACA RID: 2762
	[Serializable]
	public class ClassPrefabData
	{
		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x0600548F RID: 21647 RVA: 0x001B4030 File Offset: 0x001B2230
		public CharacterModel characterModel
		{
			get
			{
				if (this.characterModelRef != null && !string.IsNullOrEmpty(this.characterModelRef.fileName))
				{
					return (CharacterModel)this.characterModelRef.LoadByType(typeof(CharacterModel));
				}
				return null;
			}
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06005490 RID: 21648 RVA: 0x001B407C File Offset: 0x001B227C
		public string PrefabPath
		{
			get
			{
				return this._prefabRef.fileName.Replace(Path.GetExtension(this._prefabRef.fileName), string.Empty);
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06005491 RID: 21649 RVA: 0x001B40A4 File Offset: 0x001B22A4
		public GameObject Prefab
		{
			get
			{
				if (this._prefabRef == null)
				{
					return null;
				}
				return this._prefabRef.Value as GameObject;
			}
		}

		// Token: 0x04005933 RID: 22835
		[SerializeField]
		private ResourcesReference characterModelRef;

		// Token: 0x04005934 RID: 22836
		public string modalGestureText = string.Empty;

		// Token: 0x04005935 RID: 22837
		public string modalButtonText = string.Empty;

		// Token: 0x04005936 RID: 22838
		[SerializeField]
		private ResourcesReference _prefabRef;
	}
}
