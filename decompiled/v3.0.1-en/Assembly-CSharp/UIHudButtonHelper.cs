using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B15 RID: 2837
public class UIHudButtonHelper : MonoBehaviour
{
	// Token: 0x060056DB RID: 22235 RVA: 0x001BF8D0 File Offset: 0x001BDAD0
	public void Start()
	{
		foreach (UIHudButtonHelper.HudPrefab hudPrefab in this.hudPrefabs)
		{
			UIAnchor uianchor = this.FindAnchor(hudPrefab.side);
			if (uianchor != null)
			{
				if (hudPrefab.prefab.Value != null)
				{
					NGUITools.AddChild(uianchor.gameObject, hudPrefab.prefab.Value as GameObject);
				}
				else
				{
					DebugSystem.LogError("Failed to find hud button: " + hudPrefab.prefab.fileName);
				}
			}
			else
			{
				DebugSystem.LogError("Failed to find anchor: " + hudPrefab.side);
			}
		}
	}

	// Token: 0x060056DC RID: 22236 RVA: 0x001BF9B8 File Offset: 0x001BDBB8
	public UIAnchor FindAnchor(UIAnchor.Side side)
	{
		if (this._anchors == null)
		{
			this._anchors = base.GetComponentsInChildren<UIAnchor>();
		}
		foreach (UIAnchor uianchor in this._anchors)
		{
			if (uianchor.side == side)
			{
				return uianchor;
			}
		}
		return null;
	}

	// Token: 0x04005B95 RID: 23445
	[HideInInspector]
	public List<UIHudButtonHelper.HudPrefab> hudPrefabs = new List<UIHudButtonHelper.HudPrefab>();

	// Token: 0x04005B96 RID: 23446
	private UIAnchor[] _anchors;

	// Token: 0x02000B16 RID: 2838
	[Serializable]
	public class HudPrefab
	{
		// Token: 0x04005B97 RID: 23447
		public ResourcesReference prefab;

		// Token: 0x04005B98 RID: 23448
		public UIAnchor.Side side;
	}
}
