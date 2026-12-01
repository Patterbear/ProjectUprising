using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000238 RID: 568
public class CharacterPositionMonitor
{
	// Token: 0x0600130A RID: 4874 RVA: 0x0008FAC8 File Offset: 0x0008DCC8
	public CharacterPositionMonitor(GameObject characterToMonitor)
	{
		this._theCharacterBeingMonitored = characterToMonitor;
	}

	// Token: 0x14000016 RID: 22
	// (add) Token: 0x0600130B RID: 4875 RVA: 0x0008FAE4 File Offset: 0x0008DCE4
	// (remove) Token: 0x0600130C RID: 4876 RVA: 0x0008FAFC File Offset: 0x0008DCFC
	public static event Action<eAudioEnvironment> OnPlayerAudioEnvironmentChangedEvent;

	// Token: 0x14000017 RID: 23
	// (add) Token: 0x0600130D RID: 4877 RVA: 0x0008FB14 File Offset: 0x0008DD14
	// (remove) Token: 0x0600130E RID: 4878 RVA: 0x0008FB2C File Offset: 0x0008DD2C
	public static event Action<GameObject, string> GroundTypeChangedEvent;

	// Token: 0x14000018 RID: 24
	// (add) Token: 0x0600130F RID: 4879 RVA: 0x0008FB44 File Offset: 0x0008DD44
	// (remove) Token: 0x06001310 RID: 4880 RVA: 0x0008FB5C File Offset: 0x0008DD5C
	public static event Action<int> OnPlayerZoneFirstEntry;

	// Token: 0x170002CA RID: 714
	// (get) Token: 0x06001311 RID: 4881 RVA: 0x0008FB74 File Offset: 0x0008DD74
	public ZoneDescriptor CurrentZone
	{
		get
		{
			return this._currentZone;
		}
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x0008FB7C File Offset: 0x0008DD7C
	public bool GetVisitOrder(ZoneDescriptor zone, ref int order)
	{
		if (this._allZonesVisited == null)
		{
			return false;
		}
		order = this._allZonesVisited.FindIndex((ZoneDescriptor visitedZone) => visitedZone == zone);
		return order >= 0 && order < this._allZonesVisited.Count;
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x0008FBD8 File Offset: 0x0008DDD8
	public void CheckForGroundChanges(RaycastHit hit, Vector3 pos)
	{
		if (hit.transform.gameObject.layer == GameEngine.Instance.groundLayer)
		{
			if (PlayerManager.IsLocalPlayer(this._theCharacterBeingMonitored) && LevelDescriptor.current != null)
			{
				ZoneDescriptor zoneForPosition = LevelDescriptor.current.GetZoneForPosition(pos);
				if (zoneForPosition != null)
				{
					this.CheckForAudioEnvironmentChange(hit, zoneForPosition);
					this.CheckForZoneChange(hit, zoneForPosition);
				}
			}
			this.CheckForGroundTagChange(hit);
		}
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x0008FC54 File Offset: 0x0008DE54
	private void CheckForZoneChange(RaycastHit hit, ZoneDescriptor newZone)
	{
		if (newZone != this._currentZone)
		{
			this._currentZone = newZone;
			if (this._allZonesVisited == null)
			{
				this._allZonesVisited = new List<ZoneDescriptor>();
			}
			if (!this._allZonesVisited.Contains(newZone))
			{
				this._allZonesVisited.Add(newZone);
				if (CharacterPositionMonitor.OnPlayerZoneFirstEntry != null)
				{
					CharacterPositionMonitor.OnPlayerZoneFirstEntry(this._allZonesVisited.Count - 1);
				}
			}
		}
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x0008FCD0 File Offset: 0x0008DED0
	private void CheckForAudioEnvironmentChange(RaycastHit hit, ZoneDescriptor newZone)
	{
		if (newZone.environmentType != this._lastAudioEnvironment)
		{
			this._lastAudioEnvironment = newZone.environmentType;
			if (CharacterPositionMonitor.OnPlayerAudioEnvironmentChangedEvent != null)
			{
				CharacterPositionMonitor.OnPlayerAudioEnvironmentChangedEvent(newZone.environmentType);
			}
		}
	}

	// Token: 0x06001316 RID: 4886 RVA: 0x0008FD0C File Offset: 0x0008DF0C
	private void CheckForGroundTagChange(RaycastHit hit)
	{
		if (this._lastGroundGO != hit.transform.gameObject)
		{
			this._lastGroundGO = hit.transform.gameObject;
			if (this._lastGroundType != hit.transform.gameObject.tag)
			{
				if (CharacterPositionMonitor.GroundTypeChangedEvent != null)
				{
					CharacterPositionMonitor.GroundTypeChangedEvent(this._theCharacterBeingMonitored, hit.transform.gameObject.tag);
				}
				this._lastGroundType = hit.transform.gameObject.tag;
			}
		}
	}

	// Token: 0x04000F46 RID: 3910
	private eAudioEnvironment _lastAudioEnvironment;

	// Token: 0x04000F47 RID: 3911
	private string _lastGroundType = "Unknown";

	// Token: 0x04000F48 RID: 3912
	private ZoneDescriptor _currentZone;

	// Token: 0x04000F49 RID: 3913
	private List<ZoneDescriptor> _allZonesVisited;

	// Token: 0x04000F4A RID: 3914
	private GameObject _lastGroundGO;

	// Token: 0x04000F4B RID: 3915
	private GameObject _theCharacterBeingMonitored;
}
