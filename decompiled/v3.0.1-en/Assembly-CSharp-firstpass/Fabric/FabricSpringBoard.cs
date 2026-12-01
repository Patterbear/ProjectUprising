using System;
using UnityEngine;

namespace Fabric
{
	// Token: 0x02000315 RID: 789
	[ExecuteInEditMode]
	public class FabricSpringBoard : MonoBehaviour
	{
		// Token: 0x06001240 RID: 4672 RVA: 0x0004C56C File Offset: 0x0004A76C
		public FabricSpringBoard()
		{
			FabricSpringBoard._isPresent = true;
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x0004C580 File Offset: 0x0004A780
		private void OnEnable()
		{
			FabricSpringBoard._isPresent = true;
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x0004C588 File Offset: 0x0004A788
		private void Awake()
		{
			this.Load();
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x0004C590 File Offset: 0x0004A790
		public void Load()
		{
			FabricManager fabricManagerInEditor = FabricSpringBoard.GetFabricManagerInEditor();
			if (!fabricManagerInEditor)
			{
				GameObject gameObject = Resources.Load(this._fabricManagerPrefabPath, typeof(GameObject)) as GameObject;
				if (gameObject)
				{
					UnityEngine.Object.Instantiate<GameObject>(gameObject);
				}
			}
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x0004C5DC File Offset: 0x0004A7DC
		public static FabricManager GetFabricManagerInEditor()
		{
			FabricManager[] array = Resources.FindObjectsOfTypeAll(typeof(FabricManager)) as FabricManager[];
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].gameObject != null && array[i].hideFlags != HideFlags.HideInHierarchy)
				{
					return array[i];
				}
			}
			return null;
		}

		// Token: 0x04000CD8 RID: 3288
		public string _fabricManagerPrefabPath;

		// Token: 0x04000CD9 RID: 3289
		public static bool _isPresent;
	}
}
