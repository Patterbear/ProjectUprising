using System;

// Token: 0x0200095B RID: 2395
public class FactionTooltipController : TooltipController, ITooltipController<FactionTooltipData>, ITooltipController
{
	// Token: 0x06004839 RID: 18489 RVA: 0x00173E7C File Offset: 0x0017207C
	public void SetTooltipData(FactionTooltipData data)
	{
		eFaction faction = data.faction;
		this.texture.LoadMainTexture(faction.GetTexturePath());
		this.title.text = faction.GetName();
		this.description.LiteralText = faction.GetLocalizedDescription();
	}

	// Token: 0x04004D81 RID: 19841
	public UITextureAsync texture;

	// Token: 0x04004D82 RID: 19842
	public UILabel title;

	// Token: 0x04004D83 RID: 19843
	public UILabel description;
}
