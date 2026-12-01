using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009BF RID: 2495
public class InfluenceNotifications : MonoBehaviour
{
	// Token: 0x06004BA1 RID: 19361 RVA: 0x00185F70 File Offset: 0x00184170
	private void Start()
	{
		this.missionsManager = Hub.Instance.GetManager<FusionMissionsManager>();
		this.characterRecord = CharacterManager.Instance.CurrentCharacter;
	}

	// Token: 0x06004BA2 RID: 19362 RVA: 0x00185FA0 File Offset: 0x001841A0
	private void Update()
	{
		this.Render();
	}

	// Token: 0x06004BA3 RID: 19363 RVA: 0x00185FA8 File Offset: 0x001841A8
	private void Render()
	{
		int num = 0;
		num += this.missionsManager.GetCompletedMissionsCount();
		num += this.characterRecord.SpiritsRecord.newSpiritUIDs.Count;
		this.container.SetActive(num > 0);
		if (this.counter != null)
		{
			this.counter.LiteralText = num.ToString();
		}
		if (num > 0 && this._vfx == null)
		{
			this._vfx = GlobalPrefabData.Instance.notificationVFX.LoadAsChild(this.container);
			UIInsert component = this._vfx.GetComponent<UIInsert>();
			if (component != null)
			{
				component.Depth = this.container.GetComponent<UIWidget>().depth - 1;
			}
		}
	}

	// Token: 0x0400508C RID: 20620
	public GameObject container;

	// Token: 0x0400508D RID: 20621
	public UILabel counter;

	// Token: 0x0400508E RID: 20622
	private FusionMissionsManager missionsManager;

	// Token: 0x0400508F RID: 20623
	private CharacterRecord characterRecord;

	// Token: 0x04005090 RID: 20624
	private GameObject _vfx;
}
