using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200048C RID: 1164
[Serializable]
public class ScenesList : ScriptableObject
{
	// Token: 0x1700052F RID: 1327
	// (get) Token: 0x06002585 RID: 9605 RVA: 0x000E1E58 File Offset: 0x000E0058
	// (set) Token: 0x06002586 RID: 9606 RVA: 0x000E1E60 File Offset: 0x000E0060
	public List<Scene> Scenes
	{
		get
		{
			return this._scenes;
		}
		set
		{
			this._scenes = value;
		}
	}

	// Token: 0x040030A3 RID: 12451
	[SerializeField]
	private List<Scene> _scenes = new List<Scene>();
}
