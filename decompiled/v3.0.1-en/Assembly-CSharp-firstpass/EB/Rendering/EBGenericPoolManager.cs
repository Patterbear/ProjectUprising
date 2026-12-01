using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200062B RID: 1579
	public class EBGenericPoolManager<T, U> where T : EBGenericPool<U>, new() where U : EBGenericPoolType
	{
		// Token: 0x06002C92 RID: 11410 RVA: 0x000B5DD4 File Offset: 0x000B3FD4
		public void Start()
		{
			this._pools[0] = new Dictionary<string, T>();
			this._pools[1] = new Dictionary<string, T>();
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x000B5DF0 File Offset: 0x000B3FF0
		public void Register(GameObject psobject, int count, EBGenericPoolManager<T, U>.Persistence ePersistence)
		{
			if (!this._pools[(int)ePersistence].ContainsKey(psobject.name))
			{
				T value = Activator.CreateInstance<T>();
				value.Init(psobject, count);
				this._pools[(int)ePersistence][psobject.name] = value;
			}
		}

		// Token: 0x06002C94 RID: 11412 RVA: 0x000B5E40 File Offset: 0x000B4040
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

		// Token: 0x06002C95 RID: 11413 RVA: 0x000B5E7C File Offset: 0x000B407C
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

		// Token: 0x06002C96 RID: 11414 RVA: 0x000B5EB8 File Offset: 0x000B40B8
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

		// Token: 0x06002C97 RID: 11415 RVA: 0x000B5F10 File Offset: 0x000B4110
		public void Recycle(GameObject go)
		{
			T t = this.Find(go.name);
			if (t != null)
			{
				t.Recycle(go);
			}
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x000B5F44 File Offset: 0x000B4144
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

		// Token: 0x06002C99 RID: 11417 RVA: 0x000B5F98 File Offset: 0x000B4198
		public void Update()
		{
			for (int i = 0; i < this._pools.Length; i++)
			{
				foreach (T t in this._pools[i].Values)
				{
					t.Update();
				}
			}
		}

		// Token: 0x06002C9A RID: 11418 RVA: 0x000B6024 File Offset: 0x000B4224
		public void Retire()
		{
			for (int i = 0; i < this._pools.Length; i++)
			{
				foreach (T t in this._pools[i].Values)
				{
					t.Retire();
				}
			}
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x000B60B0 File Offset: 0x000B42B0
		public void Clean(EBGenericPoolManager<T, U>.Persistence ePersistence)
		{
			foreach (KeyValuePair<string, T> keyValuePair in this._pools[(int)ePersistence])
			{
				T value = keyValuePair.Value;
				value.Clean();
			}
			this._pools[(int)ePersistence].Clear();
		}

		// Token: 0x06002C9C RID: 11420 RVA: 0x000B6134 File Offset: 0x000B4334
		public void CleanAll()
		{
			this.Clean(EBGenericPoolManager<T, U>.Persistence.Always);
			this.Clean(EBGenericPoolManager<T, U>.Persistence.Temporary);
		}

		// Token: 0x04001B2C RID: 6956
		private Dictionary<string, T>[] _pools = new Dictionary<string, T>[2];

		// Token: 0x0200062C RID: 1580
		public enum Persistence
		{
			// Token: 0x04001B2E RID: 6958
			Always,
			// Token: 0x04001B2F RID: 6959
			Temporary
		}
	}
}
