using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A78 RID: 2680
public class SpiritRealmTrackListUIController : SpiritRealmUIController
{
	// Token: 0x17000D27 RID: 3367
	// (get) Token: 0x0600525D RID: 21085 RVA: 0x001A86CC File Offset: 0x001A68CC
	public List<SpiritRealmTrackUIComponent> Tracks
	{
		get
		{
			return this._tracks;
		}
	}

	// Token: 0x0600525E RID: 21086 RVA: 0x001A86D4 File Offset: 0x001A68D4
	protected override IEnumerator Refresh()
	{
		yield return base.StartCoroutine(base.Refresh());
		if (this._tracks != null)
		{
			foreach (SpiritRealmTrackUIComponent track in this._tracks)
			{
				UnityEngine.Object.Destroy(track.gameObject);
			}
			yield return null;
		}
		this._tracks = new List<SpiritRealmTrackUIComponent>();
		List<SpiritRealmTrack> eligibleTracks = this._manager.GetEligibleTracks();
		eligibleTracks.Sort((SpiritRealmTrack track1, SpiritRealmTrack track2) => track1.TierDisplayOrder.CompareTo(track2.TierDisplayOrder));
		HashSet<ShardModel> shardsUsed = new HashSet<ShardModel>();
		foreach (SpiritRealmTrack track3 in eligibleTracks)
		{
			SpiritRealmTrackUIComponent newTrack = NGUITools.AddChild(this.trackGrid.gameObject, this.listedTrackPrefab.Value as GameObject).GetComponent<SpiritRealmTrackUIComponent>();
			newTrack.SetTrack(track3);
			newTrack.OnTrackClicked += this.OnTrackClicked;
			shardsUsed.Add(track3.ShardType);
			this._tracks.Add(newTrack);
		}
		this.trackGrid.Reposition();
		this.shardsUI.SetAvailableShards(shardsUsed);
		SpiritRealmTrack firstTrack = this._manager.GetFirstEligibleTrack();
		if (firstTrack != null)
		{
			this.titleLabel.LiteralText = firstTrack.EventDisplayName;
			this.countdown.SetExpiration(string.Empty, firstTrack.GetEndTime(), "ID_UI_EXPIRED");
		}
		yield break;
	}

	// Token: 0x0600525F RID: 21087 RVA: 0x001A86F0 File Offset: 0x001A68F0
	protected override string GetInfoModalTitle()
	{
		return "ID_UI_SPIRITREALM_TRACKSDESCRIPTION_TITLE";
	}

	// Token: 0x06005260 RID: 21088 RVA: 0x001A86F8 File Offset: 0x001A68F8
	protected override string GetInfoModalBody()
	{
		return "ID_UI_SPIRITREALM_TRACKSDESCRIPTION_BODY";
	}

	// Token: 0x06005261 RID: 21089 RVA: 0x001A8700 File Offset: 0x001A6900
	private void OnTrackClicked(SpiritRealmTrackUIComponent track)
	{
		SpiritRealmUIController.ShowTrack(track.TrackData, false);
	}

	// Token: 0x06005262 RID: 21090 RVA: 0x001A8710 File Offset: 0x001A6910
	protected override void OnShardsUpdated()
	{
		for (int i = 0; i < this.shardsUI.shardCounters.Count; i++)
		{
			this.shardsUI.shardCounters[i].UpdateOwnedAmount();
		}
	}

	// Token: 0x040056CF RID: 22223
	public UIGrid trackGrid;

	// Token: 0x040056D0 RID: 22224
	public SpiritRealmShardsUIComponent shardsUI;

	// Token: 0x040056D1 RID: 22225
	public UICountdown countdown;

	// Token: 0x040056D2 RID: 22226
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference listedTrackPrefab;

	// Token: 0x040056D3 RID: 22227
	private List<SpiritRealmTrackUIComponent> _tracks;
}
