using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000776 RID: 1910
public class AbilityItemDetails : MerchantInfoItemDetails
{
	// Token: 0x060037F2 RID: 14322 RVA: 0x0013C188 File Offset: 0x0013A388
	public override void Setup(MerchantItem item)
	{
		AbilityModel abilityModel = item.Item as AbilityModel;
		if (abilityModel != null)
		{
			this.passiveContainer.SetActive(abilityModel.IsPassive);
			this.activeContainer.SetActive(abilityModel.IsActive);
			this.typeLabel.text = item.Type;
			this.gestureIcon.spriteName = abilityModel.GetGestureIcon();
		}
		else
		{
			DebugSystem.LogError("Unable to find ability, even though using AbilityItemDetails!");
		}
	}

	// Token: 0x040040DF RID: 16607
	public GameObject passiveContainer;

	// Token: 0x040040E0 RID: 16608
	public GameObject activeContainer;

	// Token: 0x040040E1 RID: 16609
	public UISprite gestureIcon;

	// Token: 0x040040E2 RID: 16610
	public UILabel typeLabel;

	// Token: 0x040040E3 RID: 16611
	public UILabel gestureDescLabel;
}
