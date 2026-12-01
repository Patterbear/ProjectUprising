using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200062D RID: 1581
	public class EBGenericPool<U> where U : EBGenericPoolType
	{
		// Token: 0x06002C9E RID: 11422 RVA: 0x000B614C File Offset: 0x000B434C
		public virtual void OnRecycle(GameObject go)
		{
			go.transform.parent = EBGenericPoolSingleton.Instance.transform;
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x000B6164 File Offset: 0x000B4364
		public virtual void OnInit(GameObject go)
		{
			go.transform.parent = EBGenericPoolSingleton.Instance.transform;
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x000B617C File Offset: 0x000B437C
		public virtual void Init(GameObject psObject, int count)
		{
			this._ready = new List<GameObject>(count);
			this._active = new List<GameObject>(count);
			for (int i = 0; i < count; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(psObject);
				this.OnInit(gameObject);
				this._ready.Add(gameObject);
			}
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x000B61D0 File Offset: 0x000B43D0
		public GameObject Use()
		{
			if (this._ready.Count > 0)
			{
				GameObject gameObject = this._ready[this._ready.Count - 1];
				this._active.Add(gameObject);
				this._ready.RemoveAt(this._ready.Count - 1);
				return gameObject;
			}
			return null;
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x000B6230 File Offset: 0x000B4430
		public List<GameObject> GetAllInReady()
		{
			if (this._ready != null && this._ready.Count > 0)
			{
				return this._ready;
			}
			return null;
		}

		// Token: 0x06002CA3 RID: 11427 RVA: 0x000B6264 File Offset: 0x000B4464
		public virtual void Recycle(GameObject go)
		{
			if (this._active.Contains(go))
			{
				this._ready.Add(go);
				this._active.Remove(go);
				this.OnRecycle(go);
			}
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x000B62A4 File Offset: 0x000B44A4
		public virtual void Update()
		{
			for (int i = this._active.Count - 1; i >= 0; i--)
			{
				if (!(this._active[i] == null))
				{
					U component = this._active[i].GetComponent<U>();
					if (component != null && !component.IsPlaying)
					{
						this.Recycle(this._active[i]);
					}
				}
			}
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x000B6330 File Offset: 0x000B4530
		public virtual void Retire()
		{
			for (int i = this._active.Count - 1; i >= 0; i--)
			{
				if (this._active[i] != null)
				{
					U component = this._active[i].GetComponent<U>();
					component.Stop();
					this.Recycle(this._active[i]);
				}
			}
			this._active.Clear();
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x000B63B0 File Offset: 0x000B45B0
		public void Clean()
		{
			this.Retire();
			int count = this._ready.Count;
			for (int i = 0; i < count; i++)
			{
				UnityEngine.Object.Destroy(this._ready[i]);
			}
		}

		// Token: 0x04001B30 RID: 6960
		public string _name;

		// Token: 0x04001B31 RID: 6961
		public List<GameObject> _ready;

		// Token: 0x04001B32 RID: 6962
		public List<GameObject> _active;
	}
}
