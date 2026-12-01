using System;
using UnityEngine;

// Token: 0x02000329 RID: 809
public class FBSettings : ScriptableObject
{
	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x060012CE RID: 4814 RVA: 0x0004E10C File Offset: 0x0004C30C
	public static FBSettings Instance
	{
		get
		{
			if (FBSettings.instance == null)
			{
				FBSettings.instance = (Resources.Load("FacebookSettings") as FBSettings);
				if (FBSettings.instance == null)
				{
					FBSettings.instance = ScriptableObject.CreateInstance<FBSettings>();
				}
			}
			return FBSettings.instance;
		}
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x0004E15C File Offset: 0x0004C35C
	public void SetAppIndex(int index)
	{
		if (this.selectedAppIndex != index)
		{
			this.selectedAppIndex = index;
			FBSettings.DirtyEditor();
		}
	}

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x060012D0 RID: 4816 RVA: 0x0004E178 File Offset: 0x0004C378
	public int SelectedAppIndex
	{
		get
		{
			return this.selectedAppIndex;
		}
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x0004E180 File Offset: 0x0004C380
	public void SetAppId(int index, string value)
	{
		if (this.appIds[index] != value)
		{
			this.appIds[index] = value;
			FBSettings.DirtyEditor();
		}
	}

	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x060012D2 RID: 4818 RVA: 0x0004E1A4 File Offset: 0x0004C3A4
	// (set) Token: 0x060012D3 RID: 4819 RVA: 0x0004E1AC File Offset: 0x0004C3AC
	public string[] AppIds
	{
		get
		{
			return this.appIds;
		}
		set
		{
			if (this.appIds != value)
			{
				this.appIds = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x0004E1C8 File Offset: 0x0004C3C8
	public void SetAppLabel(int index, string value)
	{
		if (this.appLabels[index] != value)
		{
			this.AppLabels[index] = value;
			FBSettings.DirtyEditor();
		}
	}

	// Token: 0x170001F8 RID: 504
	// (get) Token: 0x060012D5 RID: 4821 RVA: 0x0004E1EC File Offset: 0x0004C3EC
	// (set) Token: 0x060012D6 RID: 4822 RVA: 0x0004E1F4 File Offset: 0x0004C3F4
	public string[] AppLabels
	{
		get
		{
			return this.appLabels;
		}
		set
		{
			if (this.appLabels != value)
			{
				this.appLabels = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x170001F9 RID: 505
	// (get) Token: 0x060012D7 RID: 4823 RVA: 0x0004E210 File Offset: 0x0004C410
	public static string[] AllAppIds
	{
		get
		{
			return FBSettings.Instance.AppIds;
		}
	}

	// Token: 0x170001FA RID: 506
	// (get) Token: 0x060012D8 RID: 4824 RVA: 0x0004E21C File Offset: 0x0004C41C
	public static string AppId
	{
		get
		{
			return FBSettings.Instance.AppIds[FBSettings.Instance.SelectedAppIndex];
		}
	}

	// Token: 0x170001FB RID: 507
	// (get) Token: 0x060012D9 RID: 4825 RVA: 0x0004E240 File Offset: 0x0004C440
	public static bool IsValidAppId
	{
		get
		{
			return FBSettings.AppId != null && FBSettings.AppId.Length > 0 && !FBSettings.AppId.Equals("0");
		}
	}

	// Token: 0x170001FC RID: 508
	// (get) Token: 0x060012DA RID: 4826 RVA: 0x0004E27C File Offset: 0x0004C47C
	// (set) Token: 0x060012DB RID: 4827 RVA: 0x0004E288 File Offset: 0x0004C488
	public static bool Cookie
	{
		get
		{
			return FBSettings.Instance.cookie;
		}
		set
		{
			if (FBSettings.Instance.cookie != value)
			{
				FBSettings.Instance.cookie = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x060012DC RID: 4828 RVA: 0x0004E2B8 File Offset: 0x0004C4B8
	// (set) Token: 0x060012DD RID: 4829 RVA: 0x0004E2C4 File Offset: 0x0004C4C4
	public static bool Logging
	{
		get
		{
			return FBSettings.Instance.logging;
		}
		set
		{
			if (FBSettings.Instance.logging != value)
			{
				FBSettings.Instance.logging = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x060012DE RID: 4830 RVA: 0x0004E2F4 File Offset: 0x0004C4F4
	// (set) Token: 0x060012DF RID: 4831 RVA: 0x0004E300 File Offset: 0x0004C500
	public static bool Status
	{
		get
		{
			return FBSettings.Instance.status;
		}
		set
		{
			if (FBSettings.Instance.status != value)
			{
				FBSettings.Instance.status = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x060012E0 RID: 4832 RVA: 0x0004E330 File Offset: 0x0004C530
	// (set) Token: 0x060012E1 RID: 4833 RVA: 0x0004E33C File Offset: 0x0004C53C
	public static bool Xfbml
	{
		get
		{
			return FBSettings.Instance.xfbml;
		}
		set
		{
			if (FBSettings.Instance.xfbml != value)
			{
				FBSettings.Instance.xfbml = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x060012E2 RID: 4834 RVA: 0x0004E36C File Offset: 0x0004C56C
	// (set) Token: 0x060012E3 RID: 4835 RVA: 0x0004E378 File Offset: 0x0004C578
	public static string IosURLSuffix
	{
		get
		{
			return FBSettings.Instance.iosURLSuffix;
		}
		set
		{
			if (FBSettings.Instance.iosURLSuffix != value)
			{
				FBSettings.Instance.iosURLSuffix = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x060012E4 RID: 4836 RVA: 0x0004E3A0 File Offset: 0x0004C5A0
	public static string ChannelUrl
	{
		get
		{
			return "/channel.html";
		}
	}

	// Token: 0x17000202 RID: 514
	// (get) Token: 0x060012E5 RID: 4837 RVA: 0x0004E3A8 File Offset: 0x0004C5A8
	// (set) Token: 0x060012E6 RID: 4838 RVA: 0x0004E3B4 File Offset: 0x0004C5B4
	public static bool FrictionlessRequests
	{
		get
		{
			return FBSettings.Instance.frictionlessRequests;
		}
		set
		{
			if (FBSettings.Instance.frictionlessRequests != value)
			{
				FBSettings.Instance.frictionlessRequests = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x0004E3E4 File Offset: 0x0004C5E4
	private static void DirtyEditor()
	{
	}

	// Token: 0x04000CFA RID: 3322
	private const string facebookSettingsAssetName = "FacebookSettings";

	// Token: 0x04000CFB RID: 3323
	private const string facebookSettingsPath = "Facebook/Resources";

	// Token: 0x04000CFC RID: 3324
	private const string facebookSettingsAssetExtension = ".asset";

	// Token: 0x04000CFD RID: 3325
	private static FBSettings instance;

	// Token: 0x04000CFE RID: 3326
	[SerializeField]
	private int selectedAppIndex;

	// Token: 0x04000CFF RID: 3327
	[SerializeField]
	private string[] appIds = new string[]
	{
		"0"
	};

	// Token: 0x04000D00 RID: 3328
	[SerializeField]
	private string[] appLabels = new string[]
	{
		"App Name"
	};

	// Token: 0x04000D01 RID: 3329
	[SerializeField]
	private bool cookie = true;

	// Token: 0x04000D02 RID: 3330
	[SerializeField]
	private bool logging = true;

	// Token: 0x04000D03 RID: 3331
	[SerializeField]
	private bool status = true;

	// Token: 0x04000D04 RID: 3332
	[SerializeField]
	private bool xfbml;

	// Token: 0x04000D05 RID: 3333
	[SerializeField]
	private bool frictionlessRequests = true;

	// Token: 0x04000D06 RID: 3334
	[SerializeField]
	private string iosURLSuffix = string.Empty;
}
