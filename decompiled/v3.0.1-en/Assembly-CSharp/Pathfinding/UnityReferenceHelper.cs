using System;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000D3 RID: 211
	[ExecuteInEditMode]
	public class UnityReferenceHelper : MonoBehaviour
	{
		// Token: 0x0600079A RID: 1946 RVA: 0x0004609C File Offset: 0x0004429C
		public string GetGUID()
		{
			return this.guid;
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x000460A4 File Offset: 0x000442A4
		public void Awake()
		{
			this.Reset();
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x000460AC File Offset: 0x000442AC
		public void Reset()
		{
			if (this.guid == null || this.guid == string.Empty)
			{
				this.guid = Pathfinding.Util.Guid.NewGuid().ToString();
				Debug.Log("Created new GUID - " + this.guid);
			}
			else
			{
				foreach (UnityReferenceHelper unityReferenceHelper in UnityEngine.Object.FindObjectsOfType(typeof(UnityReferenceHelper)) as UnityReferenceHelper[])
				{
					if (unityReferenceHelper != this && this.guid == unityReferenceHelper.guid)
					{
						this.guid = Pathfinding.Util.Guid.NewGuid().ToString();
						Debug.Log("Created new GUID - " + this.guid);
						return;
					}
				}
			}
		}

		// Token: 0x040005D9 RID: 1497
		[SerializeField]
		[HideInInspector]
		private string guid;
	}
}
