using System;
using UnityEngine;

// Token: 0x02000551 RID: 1361
[Serializable]
public class FactionModel
{
	// Token: 0x06002B66 RID: 11110 RVA: 0x000FDF84 File Offset: 0x000FC184
	public FactionModel(eFaction faction)
	{
		this.faction = faction;
	}

	// Token: 0x040034E7 RID: 13543
	public eFaction faction;

	// Token: 0x040034E8 RID: 13544
	[Parameter("Name", "")]
	[Localized(false)]
	public string factionName;

	// Token: 0x040034E9 RID: 13545
	[Parameter("Description", "")]
	[Localized(false)]
	[TextArea]
	public string factionDescription;

	// Token: 0x040034EA RID: 13546
	[Space(15f)]
	[Parameter("Color", "")]
	public Color color = Color.white;

	// Token: 0x040034EB RID: 13547
	[ResourcesReference(typeof(Texture2D), false)]
	[Parameter("Symbol", "")]
	[Space(15f)]
	public ResourcesReference symbolTexturePath = new ResourcesReference();

	// Token: 0x040034EC RID: 13548
	public CharacterModel leader;

	// Token: 0x040034ED RID: 13549
	public string[] tierNames = new string[5];
}
