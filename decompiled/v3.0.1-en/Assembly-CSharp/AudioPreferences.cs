using System;

// Token: 0x02000220 RID: 544
public static class AudioPreferences
{
	// Token: 0x170002AE RID: 686
	// (get) Token: 0x06001291 RID: 4753 RVA: 0x0008D098 File Offset: 0x0008B298
	// (set) Token: 0x06001290 RID: 4752 RVA: 0x0008D090 File Offset: 0x0008B290
	public static bool ShowSoundLog
	{
		get
		{
			return AudioPreferences._showSoundLog;
		}
		set
		{
			AudioPreferences._showSoundLog = value;
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x06001293 RID: 4755 RVA: 0x0008D0A8 File Offset: 0x0008B2A8
	// (set) Token: 0x06001292 RID: 4754 RVA: 0x0008D0A0 File Offset: 0x0008B2A0
	public static string SoundLogFilter
	{
		get
		{
			return AudioPreferences._soundLogFilter;
		}
		set
		{
			AudioPreferences._soundLogFilter = value;
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x06001295 RID: 4757 RVA: 0x0008D0B8 File Offset: 0x0008B2B8
	// (set) Token: 0x06001294 RID: 4756 RVA: 0x0008D0B0 File Offset: 0x0008B2B0
	public static string SoundLogExclude
	{
		get
		{
			return AudioPreferences._soundLogExclude;
		}
		set
		{
			AudioPreferences._soundLogExclude = value;
		}
	}

	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x06001297 RID: 4759 RVA: 0x0008D0C8 File Offset: 0x0008B2C8
	// (set) Token: 0x06001296 RID: 4758 RVA: 0x0008D0C0 File Offset: 0x0008B2C0
	public static bool ShowDebugInfoLog
	{
		get
		{
			return AudioPreferences._showDebugInfoLog;
		}
		set
		{
			AudioPreferences._showDebugInfoLog = value;
		}
	}

	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x06001299 RID: 4761 RVA: 0x0008D0D8 File Offset: 0x0008B2D8
	// (set) Token: 0x06001298 RID: 4760 RVA: 0x0008D0D0 File Offset: 0x0008B2D0
	public static bool SaveCallstackSoundLogMsg
	{
		get
		{
			return AudioPreferences._saveCallstackSoundLogMsg;
		}
		set
		{
			AudioPreferences._saveCallstackSoundLogMsg = value;
		}
	}

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x0600129B RID: 4763 RVA: 0x0008D0E8 File Offset: 0x0008B2E8
	// (set) Token: 0x0600129A RID: 4762 RVA: 0x0008D0E0 File Offset: 0x0008B2E0
	public static bool SaveCallstackDebugMsg
	{
		get
		{
			return AudioPreferences._saveCallstackDebugMsg;
		}
		set
		{
			AudioPreferences._saveCallstackDebugMsg = value;
		}
	}

	// Token: 0x04000E72 RID: 3698
	private const string EDITOR_PREFS_KEY_SHOW_SOUND_LOG = "AUDIO_ShowSoundLog";

	// Token: 0x04000E73 RID: 3699
	private const string EDITOR_PREFS_KEY_SOUND_LOG_FILTER = "AUDIO_SoundLogFilter";

	// Token: 0x04000E74 RID: 3700
	private const string EDITOR_PREFS_KEY_SOUND_LOG_EXCLUDE = "AUDIO_SoundLogExclude";

	// Token: 0x04000E75 RID: 3701
	private const string EDITOR_PREFS_KEY_SHOW_DEBUG_INFO_LOG = "AUDIO_ShowDebugInfoLog";

	// Token: 0x04000E76 RID: 3702
	private const string EDITOR_PREFS_KEY_SAVE_CALLSTACK_FOR_SOUND_LOG_MSG = "AUDIO_SaveCallstackForSoundLogMsg";

	// Token: 0x04000E77 RID: 3703
	private const string EDITOR_PREFS_KEY_SAVE_CALLSTACK_FOR_DEBUG_MSG = "AUDIO_SaveCallstackForDebugMsg";

	// Token: 0x04000E78 RID: 3704
	private static bool _showSoundLog = false;

	// Token: 0x04000E79 RID: 3705
	private static string _soundLogFilter = string.Empty;

	// Token: 0x04000E7A RID: 3706
	private static string _soundLogExclude = string.Empty;

	// Token: 0x04000E7B RID: 3707
	private static bool _showDebugInfoLog = false;

	// Token: 0x04000E7C RID: 3708
	private static bool _saveCallstackSoundLogMsg = false;

	// Token: 0x04000E7D RID: 3709
	private static bool _saveCallstackDebugMsg = false;
}
