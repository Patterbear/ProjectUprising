using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000637 RID: 1591
	public class EBParticleCacheManager : MonoBehaviour
	{
		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06002CC4 RID: 11460 RVA: 0x000B75B8 File Offset: 0x000B57B8
		public static EBParticleCacheManager Instance
		{
			get
			{
				if (EBParticleCacheManager._Instance == null)
				{
					EBParticleCacheManager._Instance = UnityEngine.Object.FindObjectOfType<EBParticleCacheManager>();
					if (EBParticleCacheManager._Instance == null)
					{
						EBParticleCacheManager._Instance = new GameObject("EBParticleCacheManager").AddComponent<EBParticleCacheManager>();
					}
					UnityEngine.Object.DontDestroyOnLoad(EBParticleCacheManager._Instance.gameObject);
				}
				return EBParticleCacheManager._Instance;
			}
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000B7618 File Offset: 0x000B5818
		public void CurrentSceneDidLoad()
		{
			this._Particles = new Dictionary<string, GameObject>();
			this._Aquired = new Dictionary<string, List<EBParticleCacheInstance>>();
			this._FreeParticles = new Dictionary<string, List<GameObject>>();
			EBParticleCache[] array = UnityEngine.Object.FindObjectsOfType<EBParticleCache>();
			foreach (EBParticleCache particleCache in array)
			{
				EBParticleCacheManager.Instance.RegisterParticles(particleCache);
			}
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000B7674 File Offset: 0x000B5874
		private void Awake()
		{
			if (EBParticleCacheManager._Instance == null)
			{
				EBParticleCacheManager._Instance = this;
				UnityEngine.Object.DontDestroyOnLoad(this);
			}
			else if (this != EBParticleCacheManager._Instance)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000B76C0 File Offset: 0x000B58C0
		public bool Aquire(EBParticleCacheInstance cacheInstance)
		{
			string cacheReference = cacheInstance.CacheReference;
			List<GameObject> list;
			if (this._FreeParticles.TryGetValue(cacheReference, out list))
			{
				List<EBParticleCacheInstance> list2;
				if (list.Count == 0 && this._Aquired.TryGetValue(cacheInstance.CacheReference, out list2) && list2.Count > 0)
				{
					this.Release(list2[0]);
				}
				if (list.Count > 0)
				{
					cacheInstance.ParticleObject = list[0];
					list.Remove(cacheInstance.ParticleObject);
					List<EBParticleCacheInstance> list3;
					if (this._Aquired.TryGetValue(cacheInstance.CacheReference, out list3))
					{
						list3.Add(cacheInstance);
					}
					cacheInstance.ParticleObject.transform.localPosition = cacheInstance.transform.position;
					cacheInstance.ParticleObject.transform.localRotation = cacheInstance.transform.rotation;
					cacheInstance.ParticleObject.transform.localScale = cacheInstance.transform.localScale;
				}
			}
			else
			{
				Debug.LogError("Trying to get a particle from cache that doesn't exist", new object[0]);
			}
			return cacheInstance.ParticleObject != null;
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000B77DC File Offset: 0x000B59DC
		public bool Release(EBParticleCacheInstance cacheInstance)
		{
			List<EBParticleCacheInstance> list;
			if (!this._Aquired.TryGetValue(cacheInstance.CacheReference, out list))
			{
				Debug.LogError("Unable to remove instance from the cache as there are no instances available", new object[0]);
				return false;
			}
			if (!list.Remove(cacheInstance))
			{
				Debug.LogError("Unable to remove instance from the cache ", new object[0]);
				return false;
			}
			List<GameObject> list2;
			if (this._FreeParticles.TryGetValue(cacheInstance.CacheReference, out list2))
			{
				list2.Add(cacheInstance.ParticleObject);
				cacheInstance.ParticleObject = null;
			}
			return cacheInstance.ParticleObject == null;
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x000B7870 File Offset: 0x000B5A70
		public void RegisterParticles(EBParticleCache particleCache)
		{
			if (particleCache.ParticleNames.Count != particleCache.ParticleObjects.Count)
			{
				Debug.LogError("Mismatch count in particle names with objects, not registering particles!", new object[0]);
				return;
			}
			for (int i = 0; i < particleCache.ParticleNames.Count; i++)
			{
				if (!this._Particles.ContainsKey(particleCache.ParticleNames[i]))
				{
					int num = 2;
					if (particleCache.ParticleNames[i] == "fx_p_dust_puff")
					{
						num = 2;
					}
					else if (particleCache.ParticleNames[i] == "fx_p_fruit")
					{
						num = 2;
					}
					else if (particleCache.ParticleNames[i] == "fx_p_sparks")
					{
						num = 2;
					}
					else if (particleCache.ParticleNames[i] == "fx_p_sparks")
					{
						num = 2;
					}
					else if (particleCache.ParticleNames[i] == "fx_p_debris_wood")
					{
						num = 4;
					}
					else if (particleCache.ParticleNames[i] == "debris_close")
					{
						num = 4;
					}
					Debug.Log(string.Concat(new object[]
					{
						"EBParticleCacheManager adding ",
						particleCache.ParticleNames[i],
						" to cache with ",
						num,
						" limit"
					}), new object[0]);
					List<GameObject> list = new List<GameObject>(num);
					for (int j = 0; j < num; j++)
					{
						if (particleCache.ParticleObjects[i] != null)
						{
							list.Add(UnityEngine.Object.Instantiate<GameObject>(particleCache.ParticleObjects[i]));
						}
					}
					this._FreeParticles.Add(particleCache.ParticleNames[i], list);
					this._Aquired.Add(particleCache.ParticleNames[i], new List<EBParticleCacheInstance>(list.Count));
					this._Particles.Add(particleCache.ParticleNames[i], particleCache.ParticleObjects[i]);
				}
			}
		}

		// Token: 0x04001B69 RID: 7017
		private Dictionary<string, GameObject> _Particles;

		// Token: 0x04001B6A RID: 7018
		private Dictionary<string, List<EBParticleCacheInstance>> _Aquired;

		// Token: 0x04001B6B RID: 7019
		private Dictionary<string, List<GameObject>> _FreeParticles;

		// Token: 0x04001B6C RID: 7020
		private static EBParticleCacheManager _Instance;
	}
}
