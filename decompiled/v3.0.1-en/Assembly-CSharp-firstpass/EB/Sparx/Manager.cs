using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000563 RID: 1379
	public abstract class Manager : IDisposable
	{
		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x00098038 File Offset: 0x00096238
		protected Hub Hub
		{
			get
			{
				return Hub.Instance;
			}
		}

		// Token: 0x060024FC RID: 9468
		public abstract void Initialize(Config config);

		// Token: 0x060024FD RID: 9469 RVA: 0x00098040 File Offset: 0x00096240
		protected Coroutine StartCoroutine(IEnumerator fn)
		{
			return this.Hub.StartCoroutine(fn);
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x00098050 File Offset: 0x00096250
		public virtual void OnLoggedIn()
		{
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x00098054 File Offset: 0x00096254
		public virtual void OnEnteredBackground()
		{
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x00098058 File Offset: 0x00096258
		public virtual void OnEnteredForeground()
		{
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x0009805C File Offset: 0x0009625C
		public virtual void PreLoginData(Hashtable data)
		{
		}

		// Token: 0x06002502 RID: 9474 RVA: 0x00098060 File Offset: 0x00096260
		public virtual bool IsPreLoginDataComplete()
		{
			return true;
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x00098064 File Offset: 0x00096264
		public virtual void Async(string channel, string message, object payload)
		{
			this.Async(message, payload);
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x00098070 File Offset: 0x00096270
		public virtual void Async(string message, object payload)
		{
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06002505 RID: 9477 RVA: 0x00098074 File Offset: 0x00096274
		public virtual int Version
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06002506 RID: 9478 RVA: 0x00098078 File Offset: 0x00096278
		public virtual string Name
		{
			get
			{
				return base.GetType().Name;
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06002507 RID: 9479 RVA: 0x00098088 File Offset: 0x00096288
		public virtual string CacheName
		{
			get
			{
				return "cache_" + base.GetType().Name;
			}
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x000980A0 File Offset: 0x000962A0
		protected void SaveCache(object data)
		{
			string value = JSON.Stringify(data);
			PlayerPrefs.SetString(this.CacheName, value);
			PlayerPrefs.Save();
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x000980C8 File Offset: 0x000962C8
		protected object LoadCache()
		{
			string @string = PlayerPrefs.GetString(this.CacheName, string.Empty);
			if (@string == string.Empty)
			{
				return null;
			}
			object result = null;
			try
			{
				result = JSON.Parse(@string);
			}
			catch
			{
				Debug.LogError("LoadCache failed for " + this.CacheName + " ignoring cache", new object[0]);
			}
			return result;
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x0009814C File Offset: 0x0009634C
		public virtual void Dispose()
		{
		}
	}
}
