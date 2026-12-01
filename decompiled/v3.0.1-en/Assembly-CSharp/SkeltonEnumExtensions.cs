using System;

// Token: 0x02000206 RID: 518
public static class SkeltonEnumExtensions
{
	// Token: 0x060011F1 RID: 4593 RVA: 0x0008AEC8 File Offset: 0x000890C8
	public static string ToString(this eSkeletonBone bone)
	{
		switch (bone)
		{
		case eSkeletonBone.Root:
			return "h_male_rr_SH_ROOTJ";
		case eSkeletonBone.Spine:
			return "h_male_rr_SH_SpineTopJ";
		case eSkeletonBone.Neck:
			return "h_male_rr_SH_Neck01J";
		case eSkeletonBone.Head:
			return "h_male_rr_SH_HeadJ";
		case eSkeletonBone.Weapon:
			return "h_male_rr_SH_rWeaponJ";
		case eSkeletonBone.Muzzle:
			return "muzzle";
		case eSkeletonBone.HipLeft:
			return "h_male_rr_SH_lHipJ";
		case eSkeletonBone.HipRight:
			return "h_male_rr_SH_rHipJ";
		case eSkeletonBone.SpineTop:
			return "h_male_rr_SH_bSpineTopJ";
		case eSkeletonBone.Weapon2:
			return "h_male_rr_SH_rWeaponJ2";
		default:
		{
			int num = (int)bone;
			return num.ToString();
		}
		}
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x0008AF50 File Offset: 0x00089150
	public static string SkeletonPath(this eSkeletonBone bone)
	{
		switch (bone)
		{
		case eSkeletonBone.Root:
			return "h_male_rr/h_male_rr_MainC/h_male_rr_SH_ROOTJ";
		case eSkeletonBone.Spine:
			return "h_male_rr/h_male_rr_MainC/h_male_rr_SH_ROOTJ/h_male_rr_SH_Spine01J/h_male_rr_SH_SpineTopJ";
		case eSkeletonBone.Neck:
			return "h_male_rr/h_male_rr_MainC/h_male_rr_SH_ROOTJ/h_male_rr_SH_Spine01J/h_male_rr_SH_SpineTopJ/h_male_rr_SH_Neck01J";
		case eSkeletonBone.Head:
			return "h_male_rr/h_male_rr_MainC/h_male_rr_SH_ROOTJ/h_male_rr_SH_Spine01J/h_male_rr_SH_SpineTopJ/h_male_rr_SH_Neck01J/h_male_rr_SH_HeadJ";
		case eSkeletonBone.Weapon:
			return "h_male_rr/h_male_rr_MainC/h_male_rr_SH_ROOTJ/h_male_rr_SH_rWeaponJ";
		case eSkeletonBone.Muzzle:
			return "h_male_rr/h_male_rr_MainC/h_male_rr_SH_ROOTJ/weapon_bone/weaponadj_bone/muzzle";
		case eSkeletonBone.HipLeft:
			return "h_male_rr/h_male_rr_MainC/h_male_rr_SH_ROOTJ/h_male_rr_SH_lHipJ";
		case eSkeletonBone.HipRight:
			return "h_male_rr/h_male_rr_MainC/h_male_rr_SH_ROOTJ/h_male_rr_SH_rHipJ";
		case eSkeletonBone.SpineTop:
			return "h_male_rr/h_male_rr_MainC/h_male_rr_SH_ROOTJ/h_male_rr_SH_bSpineTopJ";
		case eSkeletonBone.Weapon2:
			return "h_male_rr/h_male_rr_MainC/h_male_rr_SH_ROOTJ/h_male_rr_SH_rWeaponJ2";
		default:
		{
			int num = (int)bone;
			return num.ToString();
		}
		}
	}
}
