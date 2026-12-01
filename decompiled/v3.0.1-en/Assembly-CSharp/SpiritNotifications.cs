using System;
using UnityEngine;

// Token: 0x020008E0 RID: 2272
public class SpiritNotifications : MonoBehaviour
{
	// Token: 0x060043EE RID: 17390 RVA: 0x00163BC8 File Offset: 0x00161DC8
	public void Update()
	{
		int count = CharacterManager.Instance.CurrentCharacter.SpiritsRecord.newSpiritUIDs.Count;
		this.container.SetActive(count > 0);
		this.counter.LiteralText = count.ToString();
		if (count > 0 && this._vfx == null)
		{
			this._vfx = GlobalPrefabData.Instance.notificationVFX.LoadAsChild(this.container);
			UIInsert component = this._vfx.GetComponent<UIInsert>();
			if (component != null)
			{
				component.Depth = this.container.GetComponent<UIWidget>().depth - 1;
			}
		}
	}

	// Token: 0x04004A1D RID: 18973
	public GameObject container;

	// Token: 0x04004A1E RID: 18974
	public UILabel counter;

	// Token: 0x04004A1F RID: 18975
	private GameObject _vfx;
}
