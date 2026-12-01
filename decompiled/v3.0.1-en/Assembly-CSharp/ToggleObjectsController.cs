using System;
using UnityEngine;

// Token: 0x02000ABD RID: 2749
public class ToggleObjectsController : MonoBehaviour
{
	// Token: 0x06005463 RID: 21603 RVA: 0x001B3434 File Offset: 0x001B1634
	public void Toggle()
	{
		foreach (GameObject gameObject in this.gameObjects)
		{
			gameObject.SetActive(!gameObject.activeSelf);
		}
	}

	// Token: 0x040058FB RID: 22779
	public GameObject[] gameObjects;
}
