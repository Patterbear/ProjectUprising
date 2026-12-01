using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009A8 RID: 2472
public class GuildFocusUIController : MonoBehaviour
{
	// Token: 0x06004AE7 RID: 19175 RVA: 0x001821EC File Offset: 0x001803EC
	private void Start()
	{
		this._SSIDToItemIndex = new Dictionary<string, int>();
		this._itemNameToSSID = new Dictionary<string, string>();
		GuildData currentGuild;
		if ((currentGuild = this._guildManager.CurrentGuild) != null)
		{
			string majordomoName = currentGuild.MajordomoName;
			if (majordomoName != string.Empty)
			{
				this.input_domoName.value = currentGuild.MajordomoName;
			}
			this.populateValidStarSystems(currentGuild.MajordomoTarget);
		}
		else
		{
			Debug.LogError("Could not fetch guild data. Closing GuildFocus Popup");
			this.Close();
		}
	}

	// Token: 0x06004AE8 RID: 19176 RVA: 0x0018226C File Offset: 0x0018046C
	private void populateValidStarSystems(string selectedTarget)
	{
		this.list_starSystemSelect.items = new List<string>();
		int num = 0;
		FusionSectorRoot sectorRoot = SectorMapHelper.GetSectorRoot();
		if (sectorRoot == null)
		{
			Debug.LogError("Could not fetch sector root. Closing GuildFocus Popup");
			this.Close();
		}
		foreach (FusionStarSystem fusionStarSystem in sectorRoot.StarSystemsById.Values)
		{
			if (fusionStarSystem.Status == eFusionStarSystemStatus.Open && fusionStarSystem.Enabled)
			{
				string id = fusionStarSystem.Id;
				this._SSIDToItemIndex[id] = num;
				this._itemNameToSSID[fusionStarSystem.DisplayName] = id;
				this.list_starSystemSelect.items.Add(fusionStarSystem.DisplayName.ToString());
				num++;
			}
		}
		if (selectedTarget != string.Empty && this._SSIDToItemIndex.ContainsKey(selectedTarget))
		{
			this.list_starSystemSelect.value = this.list_starSystemSelect.items[this._SSIDToItemIndex[selectedTarget]];
		}
		else
		{
			this.list_starSystemSelect.value = this.list_starSystemSelect.items[0];
		}
	}

	// Token: 0x06004AE9 RID: 19177 RVA: 0x001823C8 File Offset: 0x001805C8
	protected virtual void Awake()
	{
		if (Application.isPlaying)
		{
			this._guildManager = Hub.Instance.GetManager<GuildManager>();
		}
	}

	// Token: 0x06004AEA RID: 19178 RVA: 0x001823E4 File Offset: 0x001805E4
	private bool ValidDomoName()
	{
		string value = this.input_domoName.value;
		if (this.input_domoName.value == string.Empty)
		{
			this.label_domoNameError.enabled = true;
			return false;
		}
		if (value.Length < GuildUIController.GuildConfig.NameMinCharacters)
		{
			this.label_domoNameError.enabled = true;
			this.label_domoNameError.text = "ID_UI_Guild_NameTooShort";
			return false;
		}
		this.label_domoNameError.enabled = false;
		return true;
	}

	// Token: 0x06004AEB RID: 19179 RVA: 0x00182468 File Offset: 0x00180668
	public void OnSubmit()
	{
		if (!this.ValidDomoName())
		{
			return;
		}
		SparxAPI.ShowLoadingSpinner();
		this._guildManager.SetMajordomo(this.input_domoName.value, this._itemNameToSSID[this.list_starSystemSelect.value], delegate(eResponseCode error, GuildData guildData)
		{
			if (error.CheckAndShowModal(null))
			{
				this.OnSubmitSuccessResponse();
			}
			SparxAPI.HideLoadingSpinner();
		});
	}

	// Token: 0x06004AEC RID: 19180 RVA: 0x001824C0 File Offset: 0x001806C0
	private void OnSubmitSuccessResponse()
	{
		this.Close();
	}

	// Token: 0x06004AED RID: 19181 RVA: 0x001824C8 File Offset: 0x001806C8
	private void Close()
	{
		if (this != null)
		{
			IWindowable windowable = base.GetComponent(typeof(IWindowable)) as IWindowable;
			windowable.Window.Close();
		}
	}

	// Token: 0x04004FDD RID: 20445
	public UIInput input_domoName;

	// Token: 0x04004FDE RID: 20446
	public UILabel label_domoNameError;

	// Token: 0x04004FDF RID: 20447
	public UIPopupList list_starSystemSelect;

	// Token: 0x04004FE0 RID: 20448
	protected GuildManager _guildManager;

	// Token: 0x04004FE1 RID: 20449
	private Dictionary<string, int> _SSIDToItemIndex;

	// Token: 0x04004FE2 RID: 20450
	private Dictionary<string, string> _itemNameToSSID;
}
