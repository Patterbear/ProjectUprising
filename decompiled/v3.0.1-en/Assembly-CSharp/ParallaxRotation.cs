using System;
using UnityEngine;

// Token: 0x02000A43 RID: 2627
public class ParallaxRotation : MonoBehaviour
{
	// Token: 0x17000CFB RID: 3323
	// (get) Token: 0x0600500A RID: 20490 RVA: 0x0019B528 File Offset: 0x00199728
	// (set) Token: 0x0600500B RID: 20491 RVA: 0x0019B530 File Offset: 0x00199730
	public SpiritInstance Spirit
	{
		get
		{
			return this._spirit;
		}
		set
		{
			this.SetSpirit(value);
		}
	}

	// Token: 0x0600500C RID: 20492 RVA: 0x0019B53C File Offset: 0x0019973C
	public void Awake()
	{
		this._startRotation = base.transform.localRotation;
	}

	// Token: 0x0600500D RID: 20493 RVA: 0x0019B550 File Offset: 0x00199750
	protected void SetSpirit(SpiritInstance spirit)
	{
		if (this._spirit == spirit)
		{
			return;
		}
		this._spirit = spirit;
	}

	// Token: 0x0600500E RID: 20494 RVA: 0x0019B568 File Offset: 0x00199768
	public void Update()
	{
		if (this._parallax == null)
		{
			this._parallax = new ParallaxGyroMonitor();
		}
		this._parallax.Update();
		Vector3 rotationValue = this._parallax.RotationValue;
		float num = (this.fakeXParallax != 0f) ? this.fakeXParallax : rotationValue.x;
		float num2 = (this.fakeYParallax != 0f) ? this.fakeYParallax : rotationValue.y;
		Quaternion identity = Quaternion.identity;
		identity.eulerAngles = new Vector3(num * this.parallaxScale.x, num2 * this.parallaxScale.y, 0f);
		base.transform.localRotation = this._startRotation * identity;
	}

	// Token: 0x040054A5 RID: 21669
	[Range(-1f, 1f)]
	public float fakeXParallax;

	// Token: 0x040054A6 RID: 21670
	[Range(-1f, 1f)]
	public float fakeYParallax;

	// Token: 0x040054A7 RID: 21671
	public Vector2 parallaxScale = new Vector2(2f, 4f);

	// Token: 0x040054A8 RID: 21672
	private ParallaxGyroMonitor _parallax;

	// Token: 0x040054A9 RID: 21673
	private Quaternion _startRotation;

	// Token: 0x040054AA RID: 21674
	private SpiritInstance _spirit;
}
