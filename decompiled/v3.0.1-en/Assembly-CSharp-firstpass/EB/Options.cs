using System;

namespace EB
{
	// Token: 0x0200037B RID: 891
	public static class Options
	{
		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060015E3 RID: 5603 RVA: 0x0005BE8C File Offset: 0x0005A08C
		// (remove) Token: 0x060015E4 RID: 5604 RVA: 0x0005BEA4 File Offset: 0x0005A0A4
		public static event Action SettingsChanged;

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x0005BEBC File Offset: 0x0005A0BC
		// (set) Token: 0x060015E6 RID: 5606 RVA: 0x0005BED0 File Offset: 0x0005A0D0
		public static float SFX
		{
			get
			{
				return Options.GetOption("sfx", 1f);
			}
			set
			{
				Options.SetOption("sfx", value);
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060015E7 RID: 5607 RVA: 0x0005BEE0 File Offset: 0x0005A0E0
		// (set) Token: 0x060015E8 RID: 5608 RVA: 0x0005BEF4 File Offset: 0x0005A0F4
		public static float Music
		{
			get
			{
				return Options.GetOption("music", 1f);
			}
			set
			{
				Options.SetOption("music", value);
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060015E9 RID: 5609 RVA: 0x0005BF04 File Offset: 0x0005A104
		// (set) Token: 0x060015EA RID: 5610 RVA: 0x0005BF18 File Offset: 0x0005A118
		public static bool UseImperial
		{
			get
			{
				return Options.GetOption("units", Options.defaultUnit) == 1;
			}
			set
			{
				Options.SetOption("units", (!value) ? 0 : 1);
			}
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x0005BF34 File Offset: 0x0005A134
		public static int GetOption(string name, int def)
		{
			return SecurePrefs.GetInt(name, def);
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x0005BF40 File Offset: 0x0005A140
		public static void SetOption(string name, int value)
		{
			SecurePrefs.SetInt(name, value);
			SecurePrefs.Save();
			if (Options.SettingsChanged != null)
			{
				Options.SettingsChanged();
			}
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x0005BF70 File Offset: 0x0005A170
		public static float GetOption(string name, float def)
		{
			return SecurePrefs.GetFloat(name, def);
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x0005BF7C File Offset: 0x0005A17C
		public static void SetOption(string name, float value)
		{
			SecurePrefs.SetFloat(name, value);
			SecurePrefs.Save();
			if (Options.SettingsChanged != null)
			{
				Options.SettingsChanged();
			}
		}

		// Token: 0x04000E72 RID: 3698
		public static int defaultUnit;
	}
}
