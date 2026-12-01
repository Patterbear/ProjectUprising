using System;
using EB.Sparx;

// Token: 0x0200085D RID: 2141
public static class eRoleTypeExtensions
{
	// Token: 0x06003E8B RID: 16011 RVA: 0x00151B74 File Offset: 0x0014FD74
	public static string GetRoleName(this GuildMemberData.eRoleType role)
	{
		return "ID_UI_Role_" + role.ToString();
	}

	// Token: 0x06003E8C RID: 16012 RVA: 0x00151B8C File Offset: 0x0014FD8C
	public static bool CanEditGuild(this GuildMemberData.eRoleType role)
	{
		return role >= GuildMemberData.eRoleType.Master;
	}

	// Token: 0x06003E8D RID: 16013 RVA: 0x00151B98 File Offset: 0x0014FD98
	public static bool CanInvite(this GuildMemberData.eRoleType role)
	{
		return role >= GuildMemberData.eRoleType.Officer;
	}

	// Token: 0x06003E8E RID: 16014 RVA: 0x00151BA4 File Offset: 0x0014FDA4
	public static bool CanHandleRequests(this GuildMemberData.eRoleType role)
	{
		return role >= GuildMemberData.eRoleType.Officer;
	}

	// Token: 0x06003E8F RID: 16015 RVA: 0x00151BB0 File Offset: 0x0014FDB0
	public static bool CanEditMembers(this GuildMemberData.eRoleType role)
	{
		return role >= GuildMemberData.eRoleType.Officer;
	}

	// Token: 0x06003E90 RID: 16016 RVA: 0x00151BBC File Offset: 0x0014FDBC
	public static bool CanPromote(this GuildMemberData.eRoleType role, GuildMemberData.eRoleType potentialPromotion)
	{
		if (role == GuildMemberData.eRoleType.Master)
		{
			return role > potentialPromotion && potentialPromotion < GuildMemberData.eRoleType.Master;
		}
		return role > potentialPromotion + 1 && potentialPromotion < GuildMemberData.eRoleType.Master;
	}

	// Token: 0x06003E91 RID: 16017 RVA: 0x00151BF0 File Offset: 0x0014FDF0
	public static bool CanDemote(this GuildMemberData.eRoleType role, GuildMemberData.eRoleType potentialDemotion)
	{
		return role > potentialDemotion && potentialDemotion > GuildMemberData.eRoleType.Recruit && potentialDemotion < GuildMemberData.eRoleType.Master;
	}
}
