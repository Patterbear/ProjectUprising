using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using EB;
using UnityEngine;

// Token: 0x02000477 RID: 1143
public class ObjectManager : MonoBehaviour
{
	// Token: 0x1400005F RID: 95
	// (add) Token: 0x060024AF RID: 9391 RVA: 0x000DE4F8 File Offset: 0x000DC6F8
	// (remove) Token: 0x060024B0 RID: 9392 RVA: 0x000DE514 File Offset: 0x000DC714
	private event System.Action _onLevelCleanupCallback;

	// Token: 0x17000516 RID: 1302
	// (get) Token: 0x060024B1 RID: 9393 RVA: 0x000DE530 File Offset: 0x000DC730
	public static ObjectManager instance
	{
		get
		{
			if (!ObjectManager.Exists())
			{
				ObjectManager.instanceInternal = new GameObject
				{
					name = "ObjectManager"
				}.AddComponent<ObjectManager>();
				ObjectManager.instanceInternal.InternalInit();
			}
			return ObjectManager.instanceInternal;
		}
	}

	// Token: 0x060024B2 RID: 9394 RVA: 0x000DE574 File Offset: 0x000DC774
	private void InternalInit()
	{
		this._objectPoolRoot = GameObject.Find("ObjectManager");
		this._objectPool.Clear();
		this._inactiveObjectsRoot = new GameObject("InactiveGameObjects");
		this._inactiveObjectsRoot.transform.parent = this._objectPoolRoot.transform;
		this._inactiveObjectsRoot.SetActive(false);
	}

	// Token: 0x060024B3 RID: 9395 RVA: 0x000DE5D4 File Offset: 0x000DC7D4
	public ObjectManager.ResourceInfo Pool(string resourcePath, int count = 1)
	{
		return this.Pool(this.SafeLoadPrefab(resourcePath), count, string.Empty, null);
	}

	// Token: 0x060024B4 RID: 9396 RVA: 0x000DE5EC File Offset: 0x000DC7EC
	public static bool Exists()
	{
		return null != ObjectManager.instanceInternal;
	}

	// Token: 0x060024B5 RID: 9397 RVA: 0x000DE5FC File Offset: 0x000DC7FC
	public ObjectManager.ResourceInfo Pool(UnityEngine.Object o, int count = 1, string key = "", System.Action<UnityEngine.Object> onInstantiate = null)
	{
		if (!(o != null))
		{
			return null;
		}
		ObjectManager.ResourceInfo resourceInfo = null;
		if (this._objectPool.TryGetValue(o.name + key, out resourceInfo) && !resourceInfo.isPreloaded)
		{
			for (int i = 0; i < count; i++)
			{
				ObjectManager.ManagedInstance managedInstance = new ObjectManager.ManagedInstance();
				managedInstance.instObject = UnityEngine.Object.Instantiate(o);
				if (managedInstance.instObject is GameObject)
				{
					((GameObject)managedInstance.instObject).transform.parent = this._inactiveObjectsRoot.transform;
				}
				managedInstance.instObject.name = o.name + key;
				managedInstance.available = true;
				resourceInfo.instances.Add(managedInstance);
				if (onInstantiate != null)
				{
					onInstantiate(managedInstance.instObject);
				}
			}
			return resourceInfo;
		}
		return this.InternalRegister(o, true, count, key, onInstantiate);
	}

	// Token: 0x060024B6 RID: 9398 RVA: 0x000DE6E4 File Offset: 0x000DC8E4
	public ObjectManager.ResourceInfo Preload(string resourcePath, string key = "")
	{
		string fileName = Path.GetFileName(resourcePath);
		ObjectManager.ResourceInfo result = null;
		if (this._objectPool.TryGetValue(fileName + key, out result))
		{
			return result;
		}
		UnityEngine.Object o = this.SafeLoadPrefab(resourcePath);
		return this.InternalRegister(o, false, 0, key, null);
	}

	// Token: 0x060024B7 RID: 9399 RVA: 0x000DE728 File Offset: 0x000DC928
	public ObjectManager.ResourceInfo Preload(UnityEngine.Object o)
	{
		return this.InternalRegister(o, false, 0, string.Empty, null);
	}

	// Token: 0x060024B8 RID: 9400 RVA: 0x000DE73C File Offset: 0x000DC93C
	public void AddLevelCleanupCallback(System.Action callback)
	{
		if (GameStateManager.Instance.GetGameState<GameStateOverworld>() != null || GameStateManager.Instance.GetGameState<GameStateDungeon>() != null)
		{
			this.RemoveLevelCleanupCallback(callback);
			this._onLevelCleanupCallback = (System.Action)Delegate.Combine(this._onLevelCleanupCallback, callback);
		}
	}

	// Token: 0x060024B9 RID: 9401 RVA: 0x000DE788 File Offset: 0x000DC988
	public void RemoveLevelCleanupCallback(System.Action callback)
	{
		this._onLevelCleanupCallback = (System.Action)Delegate.Remove(this._onLevelCleanupCallback, callback);
	}

	// Token: 0x060024BA RID: 9402 RVA: 0x000DE7A4 File Offset: 0x000DC9A4
	private ObjectManager.ResourceInfo InternalRegister(UnityEngine.Object o, bool pooled, int count = 0, string key = "", System.Action<UnityEngine.Object> onInstantiate = null)
	{
		if (o == null || (pooled && count < 1))
		{
			return null;
		}
		if (!this.IsPoolable(o))
		{
			DebugSystem.LogWarning("ObjectManager::Register for GameObject " + o.name + " must support IPoolable interface");
			return null;
		}
		ObjectManager.ResourceInfo resourceInfo = null;
		if (!this._objectPool.TryGetValue(o.name + key, out resourceInfo))
		{
			resourceInfo = new ObjectManager.ResourceInfo();
			resourceInfo.isPreloaded = !pooled;
			if (string.IsNullOrEmpty(key))
			{
				if (!this.TryInstantiate(o, ref resourceInfo.unavailableInstance))
				{
					return null;
				}
				this.WarmUpInstance(resourceInfo.unavailableInstance);
				resourceInfo.unavailableInstance.name = o.name + key + "_Unavailable";
			}
			if (count > 0)
			{
				resourceInfo.instances = new List<ObjectManager.ManagedInstance>(count);
				for (int i = 0; i < count; i++)
				{
					ObjectManager.ManagedInstance managedInstance = new ObjectManager.ManagedInstance();
					if (!this.TryInstantiate(o, ref managedInstance.instObject))
					{
						return null;
					}
					managedInstance.instObject.name = o.name + key;
					managedInstance.available = true;
					resourceInfo.instances.Add(managedInstance);
					if (onInstantiate != null)
					{
						onInstantiate(managedInstance.instObject);
					}
				}
			}
			resourceInfo.name = o.name + key;
			resourceInfo.prefab = o;
			this._objectPool[o.name + key] = resourceInfo;
		}
		return resourceInfo;
	}

	// Token: 0x060024BB RID: 9403 RVA: 0x000DE920 File Offset: 0x000DCB20
	private bool TryInstantiate(UnityEngine.Object o, ref UnityEngine.Object newInstance)
	{
		newInstance = UnityEngine.Object.Instantiate(o);
		if (newInstance == null)
		{
			DebugSystem.LogError("The prefab " + o.name + " could not be instantiated.");
			return false;
		}
		if (newInstance is GameObject)
		{
			((GameObject)newInstance).transform.parent = this._inactiveObjectsRoot.transform;
		}
		return true;
	}

	// Token: 0x060024BC RID: 9404 RVA: 0x000DE988 File Offset: 0x000DCB88
	private void WarmUpInstance(UnityEngine.Object instance)
	{
		if (instance is GameObject)
		{
			foreach (Renderer renderer in ((GameObject)instance).GetComponentsInChildren<Renderer>())
			{
				foreach (Material material in renderer.sharedMaterials)
				{
					if (material != null && material.mainTexture != null)
					{
						material.mainTexture.width.ToString();
					}
				}
			}
		}
		else if (instance is FsmTemplate)
		{
			GameObject gameObject = new GameObject();
			gameObject.AddComponent<PlayMakerFSM>().SetFsmTemplate((FsmTemplate)instance);
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	// Token: 0x060024BD RID: 9405 RVA: 0x000DEA50 File Offset: 0x000DCC50
	public int Pooled(string resourcePath, string key = "")
	{
		ObjectManager.ResourceInfo resourceInfo = null;
		string fileName = Path.GetFileName(resourcePath);
		if (!this._objectPool.TryGetValue(fileName + key, out resourceInfo))
		{
			return 0;
		}
		if (resourceInfo.isPreloaded)
		{
			return 0;
		}
		ObjectManager.ResourceInfo resourceInfo2 = resourceInfo;
		return resourceInfo2.instances.Count;
	}

	// Token: 0x060024BE RID: 9406 RVA: 0x000DEA9C File Offset: 0x000DCC9C
	public UnityEngine.Object GetNext(string resourcePath, [Optional] Vector3 position, [Optional] Quaternion rotation, string key = "")
	{
		ObjectManager.ResourceInfo resourceInfo = null;
		string resourceName = Path.GetFileName(resourcePath);
		if (!this._objectPool.TryGetValue(resourceName + key, out resourceInfo))
		{
			resourceInfo = this.Preload(resourcePath, key);
			if (resourceInfo == null)
			{
				return null;
			}
		}
		if (resourceInfo.prefab == null)
		{
			UnityEngine.Debug.LogError("Could not instantiate " + resourcePath + ": no prefab found.");
			return null;
		}
		ObjectManager.ManagedInstance managedInstance = null;
		if (!resourceInfo.isPreloaded)
		{
			ObjectManager.ResourceInfo resourceInfo2 = resourceInfo;
			for (int i = 0; i < resourceInfo2.instances.Count; i++)
			{
				if (resourceInfo2.instances[i].available)
				{
					managedInstance = resourceInfo2.instances[i];
					resourceInfo2.instances[i].available = false;
					break;
				}
			}
			if (managedInstance == null)
			{
				this.Pool(resourceInfo2.prefab, 1, key, null);
				return this.GetNext(resourcePath, position, rotation, key);
			}
		}
		else
		{
			managedInstance = this._graced.Find((ObjectManager.SalvageableInstance test) => test.key == resourceName + key && test.available);
			if (managedInstance != null)
			{
				this._graced.Remove((ObjectManager.SalvageableInstance)managedInstance);
				if (managedInstance.instObject is GameObject)
				{
					((GameObject)managedInstance.instObject).transform.parent = this._objectPoolRoot.transform;
				}
			}
			else
			{
				managedInstance = new ObjectManager.SalvageableInstance(resourceName + key);
				managedInstance.instObject = UnityEngine.Object.Instantiate(resourceInfo.prefab, position, rotation);
				managedInstance.instObject.name = resourceInfo.prefab.name + key;
				resourceInfo.instances.Add(managedInstance);
			}
			managedInstance.available = false;
		}
		if (managedInstance.instObject is GameObject)
		{
			GameObject gameObject = (GameObject)managedInstance.instObject;
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(true);
			}
			gameObject.transform.position = position;
			gameObject.transform.rotation = rotation;
			gameObject.transform.parent = this._objectPoolRoot.transform;
			IPoolable poolable = gameObject.GetComponent(typeof(IPoolable)) as IPoolable;
			poolable.OnPoolActivate();
		}
		return managedInstance.instObject;
	}

	// Token: 0x060024BF RID: 9407 RVA: 0x000DED14 File Offset: 0x000DCF14
	public UnityEngine.Object GetNext(UnityEngine.Object o, [Optional] Vector3 position, [Optional] Quaternion rotation, string key = "")
	{
		return this.GetNext(o.name, position, rotation, key);
	}

	// Token: 0x060024C0 RID: 9408 RVA: 0x000DED28 File Offset: 0x000DCF28
	public bool IsPoolable(UnityEngine.Object o)
	{
		if (o == null)
		{
			DebugSystem.LogError("ObjectManager::IsPoolable source GameObject was null");
			return false;
		}
		if (o is GameObject)
		{
			IPoolable poolable = (IPoolable)((GameObject)o).GetComponent(typeof(IPoolable));
			return poolable != null;
		}
		return true;
	}

	// Token: 0x060024C1 RID: 9409 RVA: 0x000DED7C File Offset: 0x000DCF7C
	public void OnLevelGameStateEnd()
	{
		if (this._onLevelCleanupCallback != null)
		{
			this._onLevelCleanupCallback();
		}
	}

	// Token: 0x060024C2 RID: 9410 RVA: 0x000DED94 File Offset: 0x000DCF94
	public static void SafeDestroyManagedObject(UnityEngine.Object o, float delay = 0f, bool forceDestroy = false)
	{
		if (ObjectManager.Exists())
		{
			ObjectManager.instanceInternal.DestroyManagedObject(o, delay, false);
		}
	}

	// Token: 0x060024C3 RID: 9411 RVA: 0x000DEDB0 File Offset: 0x000DCFB0
	public void DestroyManagedObject(UnityEngine.Object o, float delay = 0f, bool forceDestroy = false)
	{
		if (o == null)
		{
			DebugSystem.LogError("DestroyObject::GameObject is null!");
			return;
		}
		ObjectManager.ResourceInfo resourceInfo = null;
		if (this._objectPool.TryGetValue(o.name, out resourceInfo))
		{
			ObjectManager.ManagedInstance managedInstance = resourceInfo.instances.Find((ObjectManager.ManagedInstance match) => match.instObject == o);
			if (managedInstance == null)
			{
				UnityEngine.Object.Destroy(o, delay);
				return;
			}
			if (forceDestroy)
			{
				UnityEngine.Object.Destroy(managedInstance.instObject, delay);
				resourceInfo.instances.Remove(managedInstance);
				return;
			}
			if (!resourceInfo.isPreloaded)
			{
				if (delay > 0f)
				{
					base.StartCoroutine(this.DelayedRecycle(managedInstance, delay));
				}
				else
				{
					this.Recycle(managedInstance);
				}
			}
			else if (managedInstance is ObjectManager.SalvageableInstance)
			{
				if (delay > 0f)
				{
					base.StartCoroutine(this.DelayedRecycle(managedInstance, delay));
				}
				else
				{
					this.Recycle(managedInstance);
				}
			}
			else
			{
				UnityEngine.Object.Destroy(managedInstance.instObject, delay);
				resourceInfo.instances.Remove(managedInstance);
			}
		}
		else
		{
			UnityEngine.Object.Destroy(o, delay);
		}
	}

	// Token: 0x060024C4 RID: 9412 RVA: 0x000DEEE8 File Offset: 0x000DD0E8
	private GameObject SafeLoadPrefab(string resourcePath)
	{
		GameObject gameObject = FusionLoader.Load<GameObject>(resourcePath, eFileExtension.PREFAB);
		if (gameObject == null)
		{
			DebugSystem.LogWarning("ObjectManager::Register can't instantiate prefab with path: " + resourcePath);
			return null;
		}
		return gameObject;
	}

	// Token: 0x060024C5 RID: 9413 RVA: 0x000DEF1C File Offset: 0x000DD11C
	private IEnumerator DelayedRecycle(ObjectManager.ManagedInstance inst, float delay)
	{
		yield return new WaitForSeconds(delay);
		this.Recycle(inst);
		yield break;
	}

	// Token: 0x060024C6 RID: 9414 RVA: 0x000DEF54 File Offset: 0x000DD154
	private void Recycle(ObjectManager.ManagedInstance inst)
	{
		inst.available = true;
		if (inst.instObject == null)
		{
			return;
		}
		if (inst.instObject is GameObject)
		{
			ReplicationView[] componentsInChildren = (inst.instObject as GameObject).GetComponentsInChildren<ReplicationView>();
			if (componentsInChildren != null)
			{
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].Unregister();
				}
			}
			IPoolable poolable = ((GameObject)inst.instObject).GetComponent(typeof(IPoolable)) as IPoolable;
			if (poolable != null)
			{
				poolable.OnPoolDeactivate();
			}
			((GameObject)inst.instObject).transform.parent = this._inactiveObjectsRoot.transform;
		}
		if (inst is ObjectManager.SalvageableInstance)
		{
			((ObjectManager.SalvageableInstance)inst).graceTimeRemaining = 5f;
			this._graced.Add((ObjectManager.SalvageableInstance)inst);
		}
	}

	// Token: 0x060024C7 RID: 9415 RVA: 0x000DF038 File Offset: 0x000DD238
	private void Update()
	{
		int i = 0;
		while (i < this._graced.Count)
		{
			this._graced[i].graceTimeRemaining -= UnityEngine.Time.deltaTime;
			if (this._graced[i].graceTimeRemaining <= 0f)
			{
				UnityEngine.Object.Destroy(this._graced[i].instObject);
				ObjectManager.ResourceInfo resourceInfo = null;
				if (this._objectPool.TryGetValue(this._graced[i].key, out resourceInfo))
				{
					resourceInfo.instances.Remove(this._graced[i]);
				}
				this._graced.RemoveAt(i);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x060024C8 RID: 9416 RVA: 0x000DF100 File Offset: 0x000DD300
	private void OnDestroy()
	{
		ObjectManager.instanceInternal = null;
	}

	// Token: 0x060024C9 RID: 9417 RVA: 0x000DF108 File Offset: 0x000DD308
	public void FreeMemory()
	{
		int num = 0;
		int i = 0;
		while (i < this._graced.Count)
		{
			num++;
			UnityEngine.Object.Destroy(this._graced[i].instObject);
			ObjectManager.ResourceInfo resourceInfo = null;
			if (this._objectPool.TryGetValue(this._graced[i].key, out resourceInfo))
			{
				resourceInfo.instances.Remove(this._graced[i]);
			}
			this._graced.RemoveAt(i);
		}
		foreach (KeyValuePair<string, ObjectManager.ResourceInfo> keyValuePair in this._objectPool)
		{
			ObjectManager.ResourceInfo value = keyValuePair.Value;
			if (value.unavailableInstance != null)
			{
				num++;
				UnityEngine.Object.Destroy(value.unavailableInstance);
				value.unavailableInstance = null;
			}
		}
	}

	// Token: 0x04003059 RID: 12377
	private List<ObjectManager.SalvageableInstance> _graced = new List<ObjectManager.SalvageableInstance>();

	// Token: 0x0400305A RID: 12378
	private GameObject _objectPoolRoot;

	// Token: 0x0400305B RID: 12379
	private GameObject _inactiveObjectsRoot;

	// Token: 0x0400305C RID: 12380
	private Dictionary<string, ObjectManager.ResourceInfo> _objectPool = new Dictionary<string, ObjectManager.ResourceInfo>();

	// Token: 0x0400305D RID: 12381
	private static ObjectManager instanceInternal;

	// Token: 0x02000478 RID: 1144
	public enum ePolicy
	{
		// Token: 0x04003060 RID: 12384
		SaveMemory,
		// Token: 0x04003061 RID: 12385
		ImprovePerformance
	}

	// Token: 0x02000479 RID: 1145
	public class ResourceInfo
	{
		// Token: 0x04003062 RID: 12386
		public string name;

		// Token: 0x04003063 RID: 12387
		public UnityEngine.Object prefab;

		// Token: 0x04003064 RID: 12388
		public List<ObjectManager.ManagedInstance> instances = new List<ObjectManager.ManagedInstance>();

		// Token: 0x04003065 RID: 12389
		public UnityEngine.Object unavailableInstance;

		// Token: 0x04003066 RID: 12390
		public bool isPreloaded;
	}

	// Token: 0x0200047A RID: 1146
	public class ManagedInstance
	{
		// Token: 0x04003067 RID: 12391
		public UnityEngine.Object instObject;

		// Token: 0x04003068 RID: 12392
		public int memorySize;

		// Token: 0x04003069 RID: 12393
		public bool available;
	}

	// Token: 0x0200047B RID: 1147
	public class SalvageableInstance : ObjectManager.ManagedInstance
	{
		// Token: 0x060024CC RID: 9420 RVA: 0x000DF238 File Offset: 0x000DD438
		public SalvageableInstance(string key)
		{
			this.key = key;
		}

		// Token: 0x0400306A RID: 12394
		public string key;

		// Token: 0x0400306B RID: 12395
		public float graceTimeRemaining = 5f;
	}
}
