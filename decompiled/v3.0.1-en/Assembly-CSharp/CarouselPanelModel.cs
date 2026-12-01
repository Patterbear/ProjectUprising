using System;

// Token: 0x02000938 RID: 2360
public abstract class CarouselPanelModel
{
	// Token: 0x0600471B RID: 18203
	public abstract string GetPrefabPath();

	// Token: 0x17000BD6 RID: 3030
	// (get) Token: 0x0600471C RID: 18204 RVA: 0x0016ED04 File Offset: 0x0016CF04
	// (set) Token: 0x0600471D RID: 18205 RVA: 0x0016ED0C File Offset: 0x0016CF0C
	public int Index { get; set; }
}
