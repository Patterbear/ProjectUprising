using System;
using UnityEngine;

// Token: 0x0200075F RID: 1887
public class InventoryMenuBadgeNumber : MonoBehaviour
{
	// Token: 0x0600373E RID: 14142 RVA: 0x00137454 File Offset: 0x00135654
	public void Start()
	{
		int num = 0;
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		foreach (int uid in currentCharacter.EquipmentRecord.newItemUIDs)
		{
			ItemInstance itemByUID = currentCharacter.EquipmentRecord.GetItemByUID(uid);
			if (itemByUID != null && ((this.itemTypeFilter == InventoryMenuBadgeNumber.eBadgeType.Components && itemByUID.isComponent()) || (this.itemTypeFilter == InventoryMenuBadgeNumber.eBadgeType.Items && !itemByUID.isComponent())))
			{
				num++;
			}
		}
		if (num > 0)
		{
			this.badge.SetActive(true);
			this.numberLabel.LiteralText = num.ToString();
			if (this._vfx == null)
			{
				this._vfx = GlobalPrefabData.Instance.notificationVFX.LoadAsChild(this.badge);
				UIInsert component = this._vfx.GetComponent<UIInsert>();
				if (component != null)
				{
					component.Depth = this.badge.GetComponent<UIWidget>().depth - 1;
				}
			}
		}
	}

	// Token: 0x04004009 RID: 16393
	public InventoryMenuBadgeNumber.eBadgeType itemTypeFilter;

	// Token: 0x0400400A RID: 16394
	public GameObject badge;

	// Token: 0x0400400B RID: 16395
	public UILabel numberLabel;

	// Token: 0x0400400C RID: 16396
	private GameObject _vfx;

	// Token: 0x02000760 RID: 1888
	public enum eBadgeType
	{
		// Token: 0x0400400E RID: 16398
		Items,
		// Token: 0x0400400F RID: 16399
		Components
	}
}
