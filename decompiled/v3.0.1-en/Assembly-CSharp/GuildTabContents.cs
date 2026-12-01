using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009B2 RID: 2482
public class GuildTabContents : MonoBehaviour
{
	// Token: 0x06004B34 RID: 19252 RVA: 0x00183A2C File Offset: 0x00181C2C
	public void MatchSizeAndPosition(UIWidget w)
	{
		if (!this.overrideSizeControl)
		{
			return;
		}
		if (this.sizeControl == null || w == null)
		{
			DebugSystem.LogError("Trying to MatchSizeAndPosition but null data!");
			return;
		}
		this.sizeControl.width = w.width;
		this.sizeControl.height = w.height;
		this.sizeControl.transform.position = w.transform.position;
	}

	// Token: 0x06004B35 RID: 19253 RVA: 0x00183AAC File Offset: 0x00181CAC
	protected virtual void Awake()
	{
		if (Application.isPlaying)
		{
			this._guildManager = Hub.Instance.GetManager<GuildManager>();
			GuildManager guildManager = this._guildManager;
			guildManager.OnLeft = (EB.Action)Delegate.Combine(guildManager.OnLeft, new EB.Action(this.OnLeftGuild));
			GuildManager guildManager2 = this._guildManager;
			guildManager2.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Combine(guildManager2.OnGuildInfoUpdate, new EB.Action<GuildData>(this.OnGuildInfoUpdate));
			GuildManager guildManager3 = this._guildManager;
			guildManager3.OnStatsChanged = (EB.Action<GuildStatsChangeData>)Delegate.Combine(guildManager3.OnStatsChanged, new EB.Action<GuildStatsChangeData>(this.OnStatsChanged));
		}
	}

	// Token: 0x06004B36 RID: 19254 RVA: 0x00183B4C File Offset: 0x00181D4C
	protected virtual void Start()
	{
		this._containerWidget = base.transform.parent.GetComponent<UIWidget>();
		this.MatchSizeAndPosition(this._containerWidget);
	}

	// Token: 0x06004B37 RID: 19255 RVA: 0x00183B7C File Offset: 0x00181D7C
	protected virtual void OnDestroy()
	{
		if (this._guildManager != null)
		{
			GuildManager guildManager = this._guildManager;
			guildManager.OnLeft = (EB.Action)Delegate.Remove(guildManager.OnLeft, new EB.Action(this.OnLeftGuild));
			GuildManager guildManager2 = this._guildManager;
			guildManager2.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Remove(guildManager2.OnGuildInfoUpdate, new EB.Action<GuildData>(this.OnGuildInfoUpdate));
			GuildManager guildManager3 = this._guildManager;
			guildManager3.OnStatsChanged = (EB.Action<GuildStatsChangeData>)Delegate.Remove(guildManager3.OnStatsChanged, new EB.Action<GuildStatsChangeData>(this.OnStatsChanged));
		}
	}

	// Token: 0x06004B38 RID: 19256 RVA: 0x00183C0C File Offset: 0x00181E0C
	public virtual void OnScreenRestored()
	{
	}

	// Token: 0x06004B39 RID: 19257 RVA: 0x00183C10 File Offset: 0x00181E10
	public virtual void AddScreenParameters(Hashtable parameters)
	{
	}

	// Token: 0x06004B3A RID: 19258 RVA: 0x00183C14 File Offset: 0x00181E14
	protected virtual void OnGuildInfoUpdate(GuildData guild)
	{
	}

	// Token: 0x06004B3B RID: 19259 RVA: 0x00183C18 File Offset: 0x00181E18
	protected virtual void OnLeftGuild()
	{
	}

	// Token: 0x06004B3C RID: 19260 RVA: 0x00183C1C File Offset: 0x00181E1C
	protected virtual void OnStatsChanged(GuildStatsChangeData data)
	{
	}

	// Token: 0x0400501F RID: 20511
	public UIWidget sizeControl;

	// Token: 0x04005020 RID: 20512
	[HideInInspector]
	public GuildUIController guildUIController;

	// Token: 0x04005021 RID: 20513
	public bool isSubScreen;

	// Token: 0x04005022 RID: 20514
	public bool overrideSizeControl = true;

	// Token: 0x04005023 RID: 20515
	protected GuildManager _guildManager;

	// Token: 0x04005024 RID: 20516
	private UIWidget _containerWidget;
}
