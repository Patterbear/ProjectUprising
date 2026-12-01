using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000323 RID: 803
public class FBScreen
{
	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x060012BB RID: 4795 RVA: 0x0004DFD4 File Offset: 0x0004C1D4
	// (set) Token: 0x060012BC RID: 4796 RVA: 0x0004DFDC File Offset: 0x0004C1DC
	public static bool FullScreen
	{
		get
		{
			return Screen.fullScreen;
		}
		set
		{
			Screen.fullScreen = value;
		}
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x060012BD RID: 4797 RVA: 0x0004DFE4 File Offset: 0x0004C1E4
	public static bool Resizable
	{
		get
		{
			return FBScreen.resizable;
		}
	}

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x060012BE RID: 4798 RVA: 0x0004DFEC File Offset: 0x0004C1EC
	public static int Width
	{
		get
		{
			return Screen.width;
		}
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x060012BF RID: 4799 RVA: 0x0004DFF4 File Offset: 0x0004C1F4
	public static int Height
	{
		get
		{
			return Screen.height;
		}
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x0004DFFC File Offset: 0x0004C1FC
	public static void SetResolution(int width, int height, bool fullscreen, int preferredRefreshRate = 0, params FBScreen.Layout[] layoutParams)
	{
		Screen.SetResolution(width, height, fullscreen, preferredRefreshRate);
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x0004E008 File Offset: 0x0004C208
	public static void SetAspectRatio(int width, int height, params FBScreen.Layout[] layoutParams)
	{
		int width2 = Screen.height / height * width;
		Screen.SetResolution(width2, Screen.height, Screen.fullScreen);
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x0004E030 File Offset: 0x0004C230
	public static void SetUnityPlayerEmbedCSS(string key, string value)
	{
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x0004E034 File Offset: 0x0004C234
	public static FBScreen.Layout.OptionLeft Left(float amount)
	{
		return new FBScreen.Layout.OptionLeft
		{
			Amount = amount
		};
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x0004E050 File Offset: 0x0004C250
	public static FBScreen.Layout.OptionTop Top(float amount)
	{
		return new FBScreen.Layout.OptionTop
		{
			Amount = amount
		};
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x0004E06C File Offset: 0x0004C26C
	public static FBScreen.Layout.OptionCenterHorizontal CenterHorizontal()
	{
		return new FBScreen.Layout.OptionCenterHorizontal();
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x0004E074 File Offset: 0x0004C274
	public static FBScreen.Layout.OptionCenterVertical CenterVertical()
	{
		return new FBScreen.Layout.OptionCenterVertical();
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x0004E07C File Offset: 0x0004C27C
	private static void SetLayout(IEnumerable<FBScreen.Layout> parameters)
	{
	}

	// Token: 0x04000CF7 RID: 3319
	private static bool resizable;

	// Token: 0x02000324 RID: 804
	public class Layout
	{
		// Token: 0x02000325 RID: 805
		public class OptionLeft : FBScreen.Layout
		{
			// Token: 0x04000CF8 RID: 3320
			public float Amount;
		}

		// Token: 0x02000326 RID: 806
		public class OptionTop : FBScreen.Layout
		{
			// Token: 0x04000CF9 RID: 3321
			public float Amount;
		}

		// Token: 0x02000327 RID: 807
		public class OptionCenterHorizontal : FBScreen.Layout
		{
		}

		// Token: 0x02000328 RID: 808
		public class OptionCenterVertical : FBScreen.Layout
		{
		}
	}
}
