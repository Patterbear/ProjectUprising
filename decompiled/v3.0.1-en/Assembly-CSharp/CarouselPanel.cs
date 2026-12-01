using System;
using UnityEngine;

// Token: 0x02000939 RID: 2361
public abstract class CarouselPanel : MonoBehaviour
{
	// Token: 0x17000BD7 RID: 3031
	// (get) Token: 0x0600471F RID: 18207 RVA: 0x0016ED20 File Offset: 0x0016CF20
	// (set) Token: 0x06004720 RID: 18208 RVA: 0x0016ED28 File Offset: 0x0016CF28
	private protected CarouselPanelModel Model { protected get; private set; }

	// Token: 0x06004721 RID: 18209 RVA: 0x0016ED34 File Offset: 0x0016CF34
	public void SetData(UICarousel carousel, CarouselPanelModel data)
	{
		this.parentCarousel = carousel;
		this.Model = data;
		this.SetData();
	}

	// Token: 0x06004722 RID: 18210
	public abstract void SetData();

	// Token: 0x06004723 RID: 18211 RVA: 0x0016ED4C File Offset: 0x0016CF4C
	protected virtual void Interact()
	{
	}

	// Token: 0x06004724 RID: 18212 RVA: 0x0016ED50 File Offset: 0x0016CF50
	public void OnClick()
	{
		this.parentCarousel.OnInteract(this.Model);
		this.Interact();
	}

	// Token: 0x06004725 RID: 18213 RVA: 0x0016ED6C File Offset: 0x0016CF6C
	protected virtual void OnDestroy()
	{
		this.parentCarousel = null;
	}

	// Token: 0x04004C92 RID: 19602
	private UICarousel parentCarousel;
}
