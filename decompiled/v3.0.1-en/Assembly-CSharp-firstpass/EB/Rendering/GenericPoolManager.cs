using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x020002D6 RID: 726
	public class GenericPoolManager<T, U> where T : GenericPool<U>, new() where U : GenericPoolType
	{
		// Token: 0x06001103 RID: 4355 RVA: 0x00047868 File Offset: 0x00045A68
		public void Start()
		{
			this._pools[0] = new Dictionary<string, T>();
			this._pools[1] = new Dictionary<string, T>();
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x00047884 File Offset: 0x00045A84
		public void Register(GameObject psobject, int count, GenericPoolManager<T, U>.Persistence ePersistence)
		{
			if (!this._pools[(int)ePersistence].ContainsKey(psobject.name))
			{
				T value = Activator.CreateInstance<T>();
				value.Init(psobject, count);
				this._pools[(int)ePersistence][psobject.name] = value;
			}
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x000478D4 File Offset: 0x00045AD4
		public List<GameObject> GetAllInReady(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			T t = this.Find(name);
			if (t != null)
			{
				return t.GetAllInReady();
			}
			return null;
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x00047910 File Offset: 0x00045B10
		public GameObject Use(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			T t = this.Find(name);
			if (t != null)
			{
				return t.Use();
			}
			return null;
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x0004794C File Offset: 0x00045B4C
		private T Find(string name)
		{
			T result = (T)((object)null);
			for (int i = 0; i < this._pools.Length; i++)
			{
				if (this._pools[i] != null && this._pools[i].TryGetValue(name, out result))
				{
					return result;
				}
			}
			return (T)((object)null);
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x000479A4 File Offset: 0x00045BA4
		public void Recycle(GameObject go)
		{
			T t = this.Find(go.name);
			if (t != null)
			{
				t.Recycle(go);
			}
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x000479D8 File Offset: 0x00045BD8
		public void PlayAt(string name, Vector3 pos)
		{
			GameObject gameObject = this.Use(name);
			U component = gameObject.GetComponent<U>();
			if (gameObject && component != null)
			{
				gameObject.transform.position = pos;
				component.Play();
			}
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x00047A2C File Offset: 0x00045C2C
		public void Update()
		{
			for (int i = 0; i < this._pools.Length; i++)
			{
				foreach (KeyValuePair<string, T> keyValuePair in this._pools[i])
				{
					T value = keyValuePair.Value;
					value.Update();
				}
			}
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x00047ABC File Offset: 0x00045CBC
		public void Retire()
		{
			for (int i = 0; i < this._pools.Length; i++)
			{
				foreach (KeyValuePair<string, T> keyValuePair in this._pools[i])
				{
					T value = keyValuePair.Value;
					value.Retire();
				}
			}
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x00047B4C File Offset: 0x00045D4C
		public void Clean(GenericPoolManager<T, U>.Persistence ePersistence)
		{
			foreach (KeyValuePair<string, T> keyValuePair in this._pools[(int)ePersistence])
			{
				T value = keyValuePair.Value;
				value.Clean();
			}
			this._pools[(int)ePersistence].Clear();
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x00047BD0 File Offset: 0x00045DD0
		public void CleanAll()
		{
			this.Clean(GenericPoolManager<T, U>.Persistence.Always);
			this.Clean(GenericPoolManager<T, U>.Persistence.Temporary);
		}

		// Token: 0x04000C0D RID: 3085
		private Dictionary<string, T>[] _pools = new Dictionary<string, T>[2];

		// Token: 0x020002D7 RID: 727
		public enum Persistence
		{
			// Token: 0x04000C0F RID: 3087
			Always,
			// Token: 0x04000C10 RID: 3088
			Temporary
		}
	}
}
