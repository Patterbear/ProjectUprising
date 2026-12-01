using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000638 RID: 1592
	[Serializable]
	public class EBParticleCache : MonoBehaviour
	{
		// Token: 0x06002CCB RID: 11467 RVA: 0x000B7AC0 File Offset: 0x000B5CC0
		public void CacheIfDoesntExist(string key, GameObject source)
		{
			if (!this._ParticleRefDict.ContainsKey(key))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(source);
				gameObject.transform.parent = base.transform;
				this._ParticleRefDict.Add(key, gameObject);
				Debug.Log(string.Concat(new object[]
				{
					"Caching particle ",
					source,
					" for key ",
					key
				}), new object[0]);
				this.ParticleNames.Add(key);
				this.ParticleObjects.Add(gameObject);
			}
		}

		// Token: 0x04001B6D RID: 7021
		private Dictionary<string, GameObject> _ParticleRefDict = new Dictionary<string, GameObject>();

		// Token: 0x04001B6E RID: 7022
		public List<string> ParticleNames = new List<string>();

		// Token: 0x04001B6F RID: 7023
		public List<GameObject> ParticleObjects = new List<GameObject>();
	}
}
