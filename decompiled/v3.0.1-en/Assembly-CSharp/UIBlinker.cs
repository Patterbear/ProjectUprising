using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000AE3 RID: 2787
public class UIBlinker : MonoBehaviour
{
	// Token: 0x06005550 RID: 21840 RVA: 0x001B7904 File Offset: 0x001B5B04
	public void Blink(int blinkCount, float blinkFrequency)
	{
		if (this._sprite != null)
		{
			base.StopAllCoroutines();
			base.StartCoroutine(this.BlinkCoroutine(blinkCount, blinkFrequency));
		}
	}

	// Token: 0x06005551 RID: 21841 RVA: 0x001B7938 File Offset: 0x001B5B38
	private IEnumerator BlinkCoroutine(int blinkCount, float blinkFrequency)
	{
		int counter = 0;
		WaitForSeconds wait = new WaitForSeconds(1f / (blinkFrequency * 2f));
		while (counter < blinkCount)
		{
			this._sprite.spriteName = this.blinkSpriteName;
			yield return wait;
			this._sprite.spriteName = this._normalSpriteName;
			yield return wait;
			counter++;
		}
		yield break;
	}

	// Token: 0x06005552 RID: 21842 RVA: 0x001B7970 File Offset: 0x001B5B70
	private void Start()
	{
		if (this._sprite != null)
		{
			this._normalSpriteName = this._sprite.spriteName;
		}
	}

	// Token: 0x04005A3C RID: 23100
	public string blinkSpriteName;

	// Token: 0x04005A3D RID: 23101
	public UISprite _sprite;

	// Token: 0x04005A3E RID: 23102
	private string _normalSpriteName;
}
