using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004CA RID: 1226
public class TeamManager : MonoBehaviour
{
	// Token: 0x17000592 RID: 1426
	// (get) Token: 0x06002846 RID: 10310 RVA: 0x000EECC4 File Offset: 0x000ECEC4
	public static bool HasInstance
	{
		get
		{
			return TeamManager._instance != null;
		}
	}

	// Token: 0x17000593 RID: 1427
	// (get) Token: 0x06002847 RID: 10311 RVA: 0x000EECD4 File Offset: 0x000ECED4
	public static TeamManager Instance
	{
		get
		{
			if (TeamManager._instance == null)
			{
				GameObject gameObject = new GameObject("TeamManager");
				TeamManager._instance = gameObject.AddComponent<TeamManager>();
			}
			return TeamManager._instance;
		}
	}

	// Token: 0x06002848 RID: 10312 RVA: 0x000EED0C File Offset: 0x000ECF0C
	public List<Controller> GetTeamMembersInRadius(eTeamId team, Vector3 position, float radius)
	{
		List<Controller> list = new List<Controller>();
		List<Controller> list2 = this._teamMembers[team];
		for (int i = 0; i < list2.Count; i++)
		{
			if ((list2[i].transform.position - position).sqrMagnitude < radius * radius)
			{
				list.Add(list2[i]);
			}
		}
		return list;
	}

	// Token: 0x06002849 RID: 10313 RVA: 0x000EED78 File Offset: 0x000ECF78
	public List<Controller> GetAllTeamMembers()
	{
		List<Controller> list = new List<Controller>(this.GetTeamMembers(eTeamId.Enemy));
		list.AddRange(this.GetTeamMembers(eTeamId.Player));
		return list;
	}

	// Token: 0x0600284A RID: 10314 RVA: 0x000EEDA0 File Offset: 0x000ECFA0
	public List<Controller> GetTeamMembers(eTeamId team)
	{
		if (!this._teamMembers.ContainsKey(team))
		{
			this._teamMembers[team] = new List<Controller>();
		}
		return this._teamMembers[team];
	}

	// Token: 0x0600284B RID: 10315 RVA: 0x000EEDDC File Offset: 0x000ECFDC
	public void RegisterTeamMember(Controller member)
	{
		if (member == null)
		{
			return;
		}
		if (!this._teamMembers.ContainsKey(member.CharacterModel.team))
		{
			this._teamMembers[member.CharacterModel.team] = new List<Controller>();
		}
		this._teamMembers[member.CharacterModel.team].Add(member);
	}

	// Token: 0x0600284C RID: 10316 RVA: 0x000EEE48 File Offset: 0x000ED048
	public void UnregisterTeamMember(Controller member)
	{
		if (member == null || member.CharacterModel == null || !this._teamMembers.ContainsKey(member.CharacterModel.team))
		{
			return;
		}
		this._teamMembers[member.CharacterModel.team].Remove(member);
	}

	// Token: 0x0600284D RID: 10317 RVA: 0x000EEEAC File Offset: 0x000ED0AC
	public void OnDestroy()
	{
		this._teamMembers.Clear();
		TeamManager._instance = null;
	}

	// Token: 0x040031E2 RID: 12770
	private Dictionary<eTeamId, List<Controller>> _teamMembers = new Dictionary<eTeamId, List<Controller>>();

	// Token: 0x040031E3 RID: 12771
	private static TeamManager _instance;
}
