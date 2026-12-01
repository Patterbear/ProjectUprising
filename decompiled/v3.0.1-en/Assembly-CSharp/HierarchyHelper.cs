using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000449 RID: 1097
public abstract class HierarchyHelper : MonoBehaviour
{
	// Token: 0x1400005D RID: 93
	// (add) Token: 0x06002359 RID: 9049 RVA: 0x000D78F0 File Offset: 0x000D5AF0
	// (remove) Token: 0x0600235A RID: 9050 RVA: 0x000D790C File Offset: 0x000D5B0C
	public event System.Action onHelperReloaded;

	// Token: 0x0600235B RID: 9051 RVA: 0x000D7928 File Offset: 0x000D5B28
	public static void ReloadAllHierarchyHelpers()
	{
		if (UIHierarchyHelper.Instance != null && UIHierarchyHelper.Instance.enabled)
		{
			UIHierarchyHelper.Instance.Reload(true, false, false);
		}
		if (AudioHierarchyHelper.Instance != null && AudioHierarchyHelper.Instance.enabled)
		{
			AudioHierarchyHelper.Instance.Reload(true, false, false);
		}
	}

	// Token: 0x0600235C RID: 9052 RVA: 0x000D7990 File Offset: 0x000D5B90
	public GameObject LoadAndPlace(string resourcePath, HierarchyPositionData positionData)
	{
		return this.LoadAndPlace(resourcePath, this.ResolvePosition(positionData));
	}

	// Token: 0x0600235D RID: 9053 RVA: 0x000D79A0 File Offset: 0x000D5BA0
	public GameObject LoadAndPlace(string resourcePath, Transform parent)
	{
		GameObject gameObject = FusionLoader.Load<GameObject>(resourcePath, eFileExtension.PREFAB);
		if (gameObject == null)
		{
			DebugSystem.LogError("No such prefab in Resources." + resourcePath);
			return null;
		}
		GameObject result = this.LoadAndPlace(gameObject, parent);
		Assets.Unload(gameObject);
		return result;
	}

	// Token: 0x0600235E RID: 9054 RVA: 0x000D79E4 File Offset: 0x000D5BE4
	public GameObject LoadAndPlace(GameObject prefab, HierarchyPositionData positionData)
	{
		return this.LoadAndPlace(prefab, this.ResolvePosition(positionData));
	}

	// Token: 0x0600235F RID: 9055 RVA: 0x000D79F4 File Offset: 0x000D5BF4
	public virtual GameObject LoadAndPlace(GameObject prefab, Transform parent)
	{
		if (prefab != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab);
			gameObject.name = prefab.name;
			this.Place(gameObject, parent);
			return gameObject;
		}
		return null;
	}

	// Token: 0x06002360 RID: 9056 RVA: 0x000D7A2C File Offset: 0x000D5C2C
	public void Place(GameObject instance, HierarchyPositionData positionData)
	{
		this.Place(instance, this.ResolvePosition(positionData));
	}

	// Token: 0x06002361 RID: 9057 RVA: 0x000D7A3C File Offset: 0x000D5C3C
	public void Place(GameObject instance, Transform parent)
	{
		if (parent != null)
		{
			this.AttachTo(instance.transform, parent);
		}
		this.OnLoadAndPlace(instance);
	}

	// Token: 0x06002362 RID: 9058 RVA: 0x000D7A6C File Offset: 0x000D5C6C
	public void Reload(bool closeAll = true, bool dontLoad = false, bool unloadAll = false)
	{
		this.OnAboutToReload(closeAll);
		HierarchyHelper.DynamicPrefabData[] allPrefabData = this.GetAllPrefabData();
		for (int i = 0; i < allPrefabData.Length; i++)
		{
			if (!unloadAll && allPrefabData[i].EvaluateConditions())
			{
				this.ValidateInstances(allPrefabData[i]);
				if (!dontLoad && (allPrefabData[i].instances == null || allPrefabData[i].instances.Length == 0))
				{
					this.LoadAndPlace(allPrefabData[i]);
				}
			}
			else if (allPrefabData[i].instances != null && allPrefabData[i].instances.Length > 0)
			{
				this.ClearInstances(allPrefabData[i]);
			}
		}
		this.OnReload();
		if (this.onHelperReloaded != null)
		{
			this.onHelperReloaded();
		}
	}

	// Token: 0x06002363 RID: 9059 RVA: 0x000D7B2C File Offset: 0x000D5D2C
	protected void ValidateInstances(HierarchyHelper.DynamicPrefabData data)
	{
		if (data.instances == null)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < data.instances.Length; i++)
		{
			if (data.instances[i] == null)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			this.ClearInstances(data);
		}
	}

	// Token: 0x06002364 RID: 9060 RVA: 0x000D7B84 File Offset: 0x000D5D84
	protected void ClearInstances(HierarchyHelper.DynamicPrefabData data)
	{
		for (int i = 0; i < data.instances.Length; i++)
		{
			if (data.instances[i] != null)
			{
				this.Remove(data.instances[i]);
				data.instances[i] = null;
			}
		}
		data.instances = null;
	}

	// Token: 0x06002365 RID: 9061 RVA: 0x000D7BDC File Offset: 0x000D5DDC
	protected virtual void Remove(GameObject go)
	{
		UnityEngine.Object.Destroy(go);
	}

	// Token: 0x06002366 RID: 9062 RVA: 0x000D7BE4 File Offset: 0x000D5DE4
	protected virtual void OnAboutToReload(bool closeAll)
	{
	}

	// Token: 0x06002367 RID: 9063 RVA: 0x000D7BE8 File Offset: 0x000D5DE8
	protected virtual void OnReload()
	{
	}

	// Token: 0x06002368 RID: 9064 RVA: 0x000D7BEC File Offset: 0x000D5DEC
	protected virtual void OnLoadAndPlace(GameObject placed)
	{
	}

	// Token: 0x06002369 RID: 9065
	protected abstract Transform ResolvePosition(HierarchyPositionData positionData);

	// Token: 0x0600236A RID: 9066
	protected abstract HierarchyHelper.DynamicPrefabData[] GetAllPrefabData();

	// Token: 0x0600236B RID: 9067 RVA: 0x000D7BF0 File Offset: 0x000D5DF0
	protected virtual void LoadAndPlace(HierarchyHelper.DynamicPrefabData data)
	{
		data.instances = new GameObject[data.prefabs.Count];
		for (int i = 0; i < data.prefabs.Count; i++)
		{
			if (data.prefabs[i] != null && !string.IsNullOrEmpty(data.prefabs[i].PathWithoutExtension))
			{
				data.instances[i] = this.LoadAndPlace(data.prefabs[i].PathWithoutExtension, data.positionData);
			}
		}
	}

	// Token: 0x0600236C RID: 9068 RVA: 0x000D7C80 File Offset: 0x000D5E80
	private void AttachTo(Transform toAttach, Transform parent)
	{
		Vector3 localPosition = toAttach.localPosition;
		Vector3 localScale = toAttach.localScale;
		toAttach.parent = parent;
		toAttach.localPosition = localPosition;
		toAttach.localScale = localScale;
	}

	// Token: 0x0200044A RID: 1098
	[System.Serializable]
	public class DynamicPrefabData
	{
		// Token: 0x0600236E RID: 9070 RVA: 0x000D7CDC File Offset: 0x000D5EDC
		public bool EvaluateConditions()
		{
			if (this.conditionSets == null)
			{
				return true;
			}
			for (int i = 0; i < this.conditionSets.Count; i++)
			{
				if (this.conditionSets[i].EvaluateConditions())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04002F8B RID: 12171
		public string nickname = string.Empty;

		// Token: 0x04002F8C RID: 12172
		public List<ResourcesReference> prefabs = new List<ResourcesReference>();

		// Token: 0x04002F8D RID: 12173
		[NonSerialized]
		public GameObject[] instances;

		// Token: 0x04002F8E RID: 12174
		public HierarchyPositionData positionData;

		// Token: 0x04002F8F RID: 12175
		public List<ConditionSets> conditionSets = new List<ConditionSets>();

		// Token: 0x04002F90 RID: 12176
		public bool isExpanded;
	}
}
