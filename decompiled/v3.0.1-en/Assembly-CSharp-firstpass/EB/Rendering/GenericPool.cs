using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x020002D8 RID: 728
	public class GenericPool<U> where U : GenericPoolType
	{
		// Token: 0x0600110F RID: 4367 RVA: 0x00047BE8 File Offset: 0x00045DE8
		public virtual void OnRecycle(GameObject go)
		{
			go.transform.parent = GenericPoolSingleton.Instance.transform;
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x00047C00 File Offset: 0x00045E00
		public virtual void OnInit(GameObject go)
		{
			go.transform.parent = GenericPoolSingleton.Instance.transform;
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x00047C18 File Offset: 0x00045E18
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

		// Token: 0x06001112 RID: 4370 RVA: 0x00047C6C File Offset: 0x00045E6C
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

		// Token: 0x06001113 RID: 4371 RVA: 0x00047CCC File Offset: 0x00045ECC
		public List<GameObject> GetAllInReady()
		{
			if (this._ready != null && this._ready.Count > 0)
			{
				return this._ready;
			}
			return null;
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x00047D00 File Offset: 0x00045F00
		public virtual void Recycle(GameObject go)
		{
			if (this._active.Contains(go))
			{
				this._ready.Add(go);
				this._active.Remove(go);
				this.OnRecycle(go);
			}
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x00047D40 File Offset: 0x00045F40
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

		// Token: 0x06001116 RID: 4374 RVA: 0x00047DCC File Offset: 0x00045FCC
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

		// Token: 0x06001117 RID: 4375 RVA: 0x00047E4C File Offset: 0x0004604C
		public void Clean()
		{
			this.Retire();
			int count = this._ready.Count;
			for (int i = 0; i < count; i++)
			{
				UnityEngine.Object.Destroy(this._ready[i]);
			}
		}

		// Token: 0x04000C11 RID: 3089
		public string _name;

		// Token: 0x04000C12 RID: 3090
		public List<GameObject> _ready;

		// Token: 0x04000C13 RID: 3091
		public List<GameObject> _active;
	}
}
