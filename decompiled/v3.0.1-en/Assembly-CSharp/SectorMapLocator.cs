using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020007B7 RID: 1975
public class SectorMapLocator : MonoBehaviour
{
	// Token: 0x140000AE RID: 174
	// (add) Token: 0x06003969 RID: 14697 RVA: 0x00143FA8 File Offset: 0x001421A8
	// (remove) Token: 0x0600396A RID: 14698 RVA: 0x00143FC4 File Offset: 0x001421C4
	public event Action onClick;

	// Token: 0x0600396B RID: 14699 RVA: 0x00143FE0 File Offset: 0x001421E0
	public IEnumerator Start()
	{
		yield return null;
		if (this.tapTarget != null)
		{
			this.tapTarget.gameObject.layer = LayerMask.NameToLayer("NewUI");
		}
		yield break;
	}

	// Token: 0x0600396C RID: 14700 RVA: 0x00143FFC File Offset: 0x001421FC
	public void OnClick()
	{
		if (this.onClick != null)
		{
			this.onClick();
		}
	}

	// Token: 0x0600396D RID: 14701 RVA: 0x00144014 File Offset: 0x00142214
	public void LoadPrefab(string prefab)
	{
		if (this.loadPrefabAt != null)
		{
			GameUtils.LoadChild(this.loadPrefabAt, prefab);
		}
	}

	// Token: 0x0600396E RID: 14702 RVA: 0x00144034 File Offset: 0x00142234
	public static Dictionary<string, SectorMapLocator> GetLocatorsInChildren(GameObject parent, SectorMapLocator.eLocatorType locatorType = SectorMapLocator.eLocatorType.Any)
	{
		Dictionary<string, SectorMapLocator> dictionary = new Dictionary<string, SectorMapLocator>();
		foreach (SectorMapLocator sectorMapLocator in parent.GetComponentsInChildren<SectorMapLocator>(true))
		{
			if (sectorMapLocator.ids != null && (locatorType == SectorMapLocator.eLocatorType.Any || sectorMapLocator.type == locatorType))
			{
				foreach (string key in sectorMapLocator.ids)
				{
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, sectorMapLocator);
					}
					else
					{
						DebugSystem.LogError("ERROR: Cannot have two sector locators with the same id");
					}
				}
			}
		}
		return dictionary;
	}

	// Token: 0x04004288 RID: 17032
	[Parameter("IDs", "")]
	public List<string> ids;

	// Token: 0x04004289 RID: 17033
	public GameObject loadPrefabAt;

	// Token: 0x0400428A RID: 17034
	[Parameter("Direction", "")]
	public SectorMapLocator.eDirection direction;

	// Token: 0x0400428B RID: 17035
	[Parameter("Type", "")]
	public SectorMapLocator.eLocatorType type;

	// Token: 0x0400428C RID: 17036
	public UIWidget tapTarget;

	// Token: 0x020007B8 RID: 1976
	public enum eLocatorType
	{
		// Token: 0x0400428F RID: 17039
		Any,
		// Token: 0x04004290 RID: 17040
		System,
		// Token: 0x04004291 RID: 17041
		World,
		// Token: 0x04004292 RID: 17042
		SocialSpace
	}

	// Token: 0x020007B9 RID: 1977
	public enum eDirection
	{
		// Token: 0x04004294 RID: 17044
		Left,
		// Token: 0x04004295 RID: 17045
		Right,
		// Token: 0x04004296 RID: 17046
		Up,
		// Token: 0x04004297 RID: 17047
		Down
	}
}
