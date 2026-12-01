using System;
using EB;
using UnityEngine;

// Token: 0x02000A61 RID: 2657
public class SpawnFontAtlasLabels : MonoBehaviour
{
	// Token: 0x0600516D RID: 20845 RVA: 0x001A267C File Offset: 0x001A087C
	private void Start()
	{
		Language language = Localizer.Current;
		if (language == Language.English || language == Language.French || language == Language.Spanish || language == Language.German || language == Language.Italian)
		{
			for (int i = 0; i < this.fontPrefabs.Length; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.fontPrefabs[i]);
				gameObject.transform.parent = base.transform.parent;
				gameObject.transform.position = Vector3.up * float.MaxValue;
			}
		}
	}

	// Token: 0x040055F3 RID: 22003
	public GameObject[] fontPrefabs;
}
