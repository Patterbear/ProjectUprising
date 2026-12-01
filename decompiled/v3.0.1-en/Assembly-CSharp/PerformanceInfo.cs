using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200061C RID: 1564
public class PerformanceInfo
{
	// Token: 0x060032C8 RID: 13000 RVA: 0x00121670 File Offset: 0x0011F870
	public PerformanceInfo(object data)
	{
		object obj = Dot.Object("profile", data, null);
		this.ProfileName = Dot.String("name", obj, "no name");
		this.ProfileId = Dot.String("_id", obj, "no id");
		this.Environments = new PerformanceInfo.EnvironmentInfo[1];
		foreach (object obj2 in Enum.GetValues(typeof(PerformanceInfo.eENVIRONMENT)))
		{
			object obj3 = Dot.Object(obj2.ToString(), obj, null);
			if (obj3 == null)
			{
				this.Environments[(int)obj2] = new PerformanceInfo.EnvironmentInfo();
				this.Environments[(int)obj2].SetDefaults();
			}
			else
			{
				this.Environments[(int)obj2] = new PerformanceInfo.EnvironmentInfo();
				this.Environments[(int)obj2].targetFrameRate = Dot.Integer("tfr", obj3, 30);
				this.Environments[(int)obj2].enemyFadeTime = Dot.Integer("eft", obj3, 5);
				this.Environments[(int)obj2].resolutionScale = Dot.Integer("rs", obj3, 100);
				this.Environments[(int)obj2].objectManagerPolicy = (PerformanceInfo.eOBJECT_MANAGER_POLICY)Dot.Integer("omp", obj3, 0);
				this.Environments[(int)obj2].facialExpressionsEnabled = Dot.Bool("fee", obj3, false);
				this.Environments[(int)obj2].msaa = (PerformanceInfo.eMSAA)Dot.Integer("aa", obj3, 0);
				this.Environments[(int)obj2].msaaScale = Dot.Integer("aas", obj3, 100);
				this.Environments[(int)obj2].lod = Dot.Integer("l", obj3, 100);
				this.Environments[(int)obj2].reflectionQuality = (PerformanceInfo.eREFLECTION_QUALITY)Dot.Integer("rlq", obj3, -1);
				this.Environments[(int)obj2].reflectedLayers = Dot.Integer("rl", obj3, 0);
				this.Environments[(int)obj2].particleQuality = (PerformanceInfo.ePARTICLE_QUALITY)Dot.Integer("pq", obj3, 2);
				this.Environments[(int)obj2].socialSpaceQuality = (PerformanceInfo.eSOCIAL_SPACE_QUALITY)Dot.Integer("ssq", obj3, 0);
				this.Environments[(int)obj2].transitionQuality = (PerformanceInfo.eTRANSITION_QUALITY)Dot.Integer("tq", obj3, 0);
				this.Environments[(int)obj2].postFXQuality = (PerformanceInfo.ePOSTFX_QUALITY)Dot.Integer("pfxq", obj3, -1);
				ArrayList arrayList = Dot.Array("pfx", obj3, null);
				if (arrayList != null)
				{
					this.Environments[(int)obj2].postFX = new PerformanceInfo.ePOSTFX[arrayList.Count];
					for (int i = 0; i < arrayList.Count; i++)
					{
						this.Environments[(int)obj2].postFX[i] = (PerformanceInfo.ePOSTFX)Convert.ToInt32(arrayList[i]);
					}
				}
				else
				{
					this.Environments[(int)obj2].postFX = new PerformanceInfo.ePOSTFX[0];
				}
				this.Environments[(int)obj2].shadowQuality = (PerformanceInfo.eSHADOW_QUALITY)Dot.Integer("sq", obj3, -1);
				this.Environments[(int)obj2].uiResolution = (PerformanceInfo.eUI_RESOLUTION)Dot.Integer("ui", obj3, 2);
			}
		}
		this.scenesToEnvironment.Clear();
		ArrayList arrayList2 = Dot.Array("scenes", data, null);
		if (arrayList2 != null)
		{
			foreach (object obj4 in arrayList2)
			{
				string text = Dot.String("name", obj4, string.Empty);
				int num = Dot.Integer("env", obj4, -1);
				if (text != string.Empty && num != -1 && num < 1)
				{
					this.scenesToEnvironment[text] = (PerformanceInfo.eENVIRONMENT)num;
				}
			}
		}
	}

	// Token: 0x060032C9 RID: 13001 RVA: 0x00121AD8 File Offset: 0x0011FCD8
	public PerformanceInfo.eENVIRONMENT EnvironmentForScene(string sceneName)
	{
		if (this.scenesToEnvironment.ContainsKey(sceneName))
		{
			return this.scenesToEnvironment[sceneName];
		}
		UnityEngine.Debug.Log("PeformanceInfo:EnvironmentForScene scene not found: " + sceneName);
		return PerformanceInfo.eENVIRONMENT.World;
	}

	// Token: 0x060032CA RID: 13002 RVA: 0x00121B0C File Offset: 0x0011FD0C
	public PerformanceInfo.EnvironmentInfo EnvironmentInfoForScene(string sceneName)
	{
		PerformanceInfo.eENVIRONMENT eENVIRONMENT = this.EnvironmentForScene(sceneName);
		return this.Environments[(int)eENVIRONMENT];
	}

	// Token: 0x04003A54 RID: 14932
	public const int ePLATFORM_COUNT = 2;

	// Token: 0x04003A55 RID: 14933
	public const int eENVIRONMENT_COUNT = 1;

	// Token: 0x04003A56 RID: 14934
	public const int eMSAA_COUNT = 4;

	// Token: 0x04003A57 RID: 14935
	public const int eANISOTROPIC_COUNT = 3;

	// Token: 0x04003A58 RID: 14936
	public const int ePARTICLE_QUALITY_COUNT = 3;

	// Token: 0x04003A59 RID: 14937
	public const int eSOCIAL_SPACE_QUALITY_COUNT = 3;

	// Token: 0x04003A5A RID: 14938
	public const int eTRAIL_QUALITY_COUNT = 4;

	// Token: 0x04003A5B RID: 14939
	public const int ePOSTFX_QUALITY_COUNT = 3;

	// Token: 0x04003A5C RID: 14940
	public const int ePOSTFX_COUNT = 4;

	// Token: 0x04003A5D RID: 14941
	public const int eREFLECTION_QUALITY_COUNT = 3;

	// Token: 0x04003A5E RID: 14942
	public const int eLENS_FLARE_QUALITY_COUNT = 3;

	// Token: 0x04003A5F RID: 14943
	public const int eSHADOW_QUALITY_COUNT = 3;

	// Token: 0x04003A60 RID: 14944
	public const int eVISIBILITY_CULLING_COUNT = 2;

	// Token: 0x04003A61 RID: 14945
	public const int eUI_RESOLUTION_COUNT = 3;

	// Token: 0x04003A62 RID: 14946
	public const int eAUDIO_SAMPLING_RATE_COUNT = 2;

	// Token: 0x04003A63 RID: 14947
	public const int eOBJECT_MANAGER_POLICY_COUNT = 2;

	// Token: 0x04003A64 RID: 14948
	public const int eTRANSITION_QUALITY_COUNT = 3;

	// Token: 0x04003A65 RID: 14949
	public string ProfileName = "unloaded";

	// Token: 0x04003A66 RID: 14950
	public string ProfileId = "unloaded";

	// Token: 0x04003A67 RID: 14951
	public PerformanceInfo.EnvironmentInfo[] Environments;

	// Token: 0x04003A68 RID: 14952
	private Dictionary<string, PerformanceInfo.eENVIRONMENT> scenesToEnvironment = new Dictionary<string, PerformanceInfo.eENVIRONMENT>();

	// Token: 0x0200061D RID: 1565
	public enum ePLATFORM
	{
		// Token: 0x04003A6A RID: 14954
		iOS,
		// Token: 0x04003A6B RID: 14955
		Android
	}

	// Token: 0x0200061E RID: 1566
	public enum eENVIRONMENT
	{
		// Token: 0x04003A6D RID: 14957
		World
	}

	// Token: 0x0200061F RID: 1567
	public enum eMSAA
	{
		// Token: 0x04003A6F RID: 14959
		x1,
		// Token: 0x04003A70 RID: 14960
		x2 = 2,
		// Token: 0x04003A71 RID: 14961
		x4 = 4,
		// Token: 0x04003A72 RID: 14962
		x8 = 8
	}

	// Token: 0x02000620 RID: 1568
	public enum eANISOTROPIC
	{
		// Token: 0x04003A74 RID: 14964
		Disable,
		// Token: 0x04003A75 RID: 14965
		Enable,
		// Token: 0x04003A76 RID: 14966
		ForceEnable
	}

	// Token: 0x02000621 RID: 1569
	public enum ePARTICLE_QUALITY
	{
		// Token: 0x04003A78 RID: 14968
		Low,
		// Token: 0x04003A79 RID: 14969
		Med,
		// Token: 0x04003A7A RID: 14970
		High
	}

	// Token: 0x02000622 RID: 1570
	public enum eSOCIAL_SPACE_QUALITY
	{
		// Token: 0x04003A7C RID: 14972
		Low,
		// Token: 0x04003A7D RID: 14973
		Med,
		// Token: 0x04003A7E RID: 14974
		High
	}

	// Token: 0x02000623 RID: 1571
	public enum eTRAIL_QUALITY
	{
		// Token: 0x04003A80 RID: 14976
		Off = -1,
		// Token: 0x04003A81 RID: 14977
		Low,
		// Token: 0x04003A82 RID: 14978
		Med,
		// Token: 0x04003A83 RID: 14979
		High
	}

	// Token: 0x02000624 RID: 1572
	public enum ePOSTFX_QUALITY
	{
		// Token: 0x04003A85 RID: 14981
		Off = -1,
		// Token: 0x04003A86 RID: 14982
		Low,
		// Token: 0x04003A87 RID: 14983
		High
	}

	// Token: 0x02000625 RID: 1573
	public enum ePOSTFX
	{
		// Token: 0x04003A89 RID: 14985
		Vignette,
		// Token: 0x04003A8A RID: 14986
		Bloom,
		// Token: 0x04003A8B RID: 14987
		Warp,
		// Token: 0x04003A8C RID: 14988
		LowResParticles
	}

	// Token: 0x02000626 RID: 1574
	public enum eREFLECTION_QUALITY
	{
		// Token: 0x04003A8E RID: 14990
		Off = -1,
		// Token: 0x04003A8F RID: 14991
		Low,
		// Token: 0x04003A90 RID: 14992
		High
	}

	// Token: 0x02000627 RID: 1575
	public enum eLENS_FLARE_QUALITY
	{
		// Token: 0x04003A92 RID: 14994
		Off = -1,
		// Token: 0x04003A93 RID: 14995
		Low,
		// Token: 0x04003A94 RID: 14996
		High
	}

	// Token: 0x02000628 RID: 1576
	public enum eSHADOW_QUALITY
	{
		// Token: 0x04003A96 RID: 14998
		Off = -1,
		// Token: 0x04003A97 RID: 14999
		Low,
		// Token: 0x04003A98 RID: 15000
		High
	}

	// Token: 0x02000629 RID: 1577
	public enum eVISIBILITY_CULLING
	{
		// Token: 0x04003A9A RID: 15002
		Low,
		// Token: 0x04003A9B RID: 15003
		High
	}

	// Token: 0x0200062A RID: 1578
	public enum eUI_RESOLUTION
	{
		// Token: 0x04003A9D RID: 15005
		SD,
		// Token: 0x04003A9E RID: 15006
		HD,
		// Token: 0x04003A9F RID: 15007
		Default
	}

	// Token: 0x0200062B RID: 1579
	public enum eAUDIO_SAMPLING_RATE
	{
		// Token: 0x04003AA1 RID: 15009
		S24,
		// Token: 0x04003AA2 RID: 15010
		S48
	}

	// Token: 0x0200062C RID: 1580
	public enum eOBJECT_MANAGER_POLICY
	{
		// Token: 0x04003AA4 RID: 15012
		SaveMemory,
		// Token: 0x04003AA5 RID: 15013
		ImprovePerformance
	}

	// Token: 0x0200062D RID: 1581
	public enum eTRANSITION_QUALITY
	{
		// Token: 0x04003AA7 RID: 15015
		Off,
		// Token: 0x04003AA8 RID: 15016
		Low,
		// Token: 0x04003AA9 RID: 15017
		High
	}

	// Token: 0x0200062E RID: 1582
	public class EnvironmentInfo
	{
		// Token: 0x060032CC RID: 13004 RVA: 0x00121B34 File Offset: 0x0011FD34
		public void SetDefaults()
		{
			this.targetFrameRate = 30;
			this.enemyFadeTime = 5;
			this.resolutionScale = 100;
			this.objectManagerPolicy = PerformanceInfo.eOBJECT_MANAGER_POLICY.SaveMemory;
			this.facialExpressionsEnabled = false;
			this.msaa = PerformanceInfo.eMSAA.x1;
			this.msaaScale = 100;
			this.lod = 100;
			this.reflectionQuality = PerformanceInfo.eREFLECTION_QUALITY.Off;
			this.reflectedLayers = 0;
			this.particleQuality = PerformanceInfo.ePARTICLE_QUALITY.High;
			this.socialSpaceQuality = PerformanceInfo.eSOCIAL_SPACE_QUALITY.Low;
			this.transitionQuality = PerformanceInfo.eTRANSITION_QUALITY.Off;
			this.postFXQuality = PerformanceInfo.ePOSTFX_QUALITY.Off;
			this.postFX = new PerformanceInfo.ePOSTFX[0];
			this.shadowQuality = PerformanceInfo.eSHADOW_QUALITY.Off;
			this.uiResolution = PerformanceInfo.eUI_RESOLUTION.Default;
		}

		// Token: 0x04003AAA RID: 15018
		public int targetFrameRate;

		// Token: 0x04003AAB RID: 15019
		public int enemyFadeTime;

		// Token: 0x04003AAC RID: 15020
		public int resolutionScale;

		// Token: 0x04003AAD RID: 15021
		public PerformanceInfo.eOBJECT_MANAGER_POLICY objectManagerPolicy;

		// Token: 0x04003AAE RID: 15022
		public bool facialExpressionsEnabled;

		// Token: 0x04003AAF RID: 15023
		public PerformanceInfo.eMSAA msaa;

		// Token: 0x04003AB0 RID: 15024
		public int msaaScale;

		// Token: 0x04003AB1 RID: 15025
		public int lod;

		// Token: 0x04003AB2 RID: 15026
		public PerformanceInfo.eREFLECTION_QUALITY reflectionQuality;

		// Token: 0x04003AB3 RID: 15027
		public int reflectedLayers;

		// Token: 0x04003AB4 RID: 15028
		public PerformanceInfo.ePARTICLE_QUALITY particleQuality;

		// Token: 0x04003AB5 RID: 15029
		public PerformanceInfo.eSOCIAL_SPACE_QUALITY socialSpaceQuality;

		// Token: 0x04003AB6 RID: 15030
		public PerformanceInfo.eTRANSITION_QUALITY transitionQuality;

		// Token: 0x04003AB7 RID: 15031
		public PerformanceInfo.ePOSTFX_QUALITY postFXQuality;

		// Token: 0x04003AB8 RID: 15032
		public PerformanceInfo.ePOSTFX[] postFX;

		// Token: 0x04003AB9 RID: 15033
		public PerformanceInfo.eSHADOW_QUALITY shadowQuality;

		// Token: 0x04003ABA RID: 15034
		public PerformanceInfo.eUI_RESOLUTION uiResolution;
	}
}
