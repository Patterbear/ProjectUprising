using System;
using System.Collections;
using UnityEngine;

// Token: 0x020002C4 RID: 708
public class DecalDestroy : MonoBehaviour
{
	// Token: 0x060017CF RID: 6095 RVA: 0x000A6D70 File Offset: 0x000A4F70
	private void Awake()
	{
		UnityEngine.Object.Destroy(base.gameObject, this.lifeTime);
		base.StartCoroutine(this.FadeOut(400f));
	}

	// Token: 0x060017D0 RID: 6096 RVA: 0x000A6D98 File Offset: 0x000A4F98
	private IEnumerator FadeOut(float time)
	{
		float index = 1f;
		float rate = 1f / time;
		while (index >= 0f)
		{
			index -= rate;
			Color tmpColor = base.gameObject.GetComponent<Renderer>().material.color;
			tmpColor.a = index;
			base.gameObject.GetComponent<Renderer>().material.color = tmpColor;
			yield return null;
		}
		yield break;
	}

	// Token: 0x04001326 RID: 4902
	private float lifeTime = 10f;
}
