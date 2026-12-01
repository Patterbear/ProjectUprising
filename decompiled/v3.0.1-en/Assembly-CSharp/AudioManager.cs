using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using Fabric;
using UnityEngine;

// Token: 0x0200021A RID: 538
public class AudioManager : IDebuggable
{
	// Token: 0x0600126A RID: 4714 RVA: 0x0008C8F0 File Offset: 0x0008AAF0
	private AudioManager()
	{
		this.InitializeSoundFolders();
		if (UserData.IsAmbienceMute)
		{
			this.SetUserVolumeMute(AudioManager.eSoundFolders.Ambience);
		}
		if (UserData.IsMusicMute)
		{
			this.SetUserVolumeMute(AudioManager.eSoundFolders.Music | AudioManager.eSoundFolders.UIMusic | AudioManager.eSoundFolders.SectorMap);
		}
		if (UserData.IsSfxMute)
		{
			this.SetUserVolumeMute(AudioManager.eSoundFolders.SFX | AudioManager.eSoundFolders.UI | AudioManager.eSoundFolders.Dialogue);
		}
		AudioListener.volume = ((!UserData.AudioEnabled) ? 0f : 1f);
		this._levelEmitters = new List<FusionAmbientEventTrigger>();
	}

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x0600126C RID: 4716 RVA: 0x0008C984 File Offset: 0x0008AB84
	public static AudioManager Instance
	{
		get
		{
			if (AudioManager._instance == null)
			{
				AudioManager._instance = new AudioManager();
			}
			return AudioManager._instance;
		}
	}

	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x0600126D RID: 4717 RVA: 0x0008C9A0 File Offset: 0x0008ABA0
	public static bool Exists
	{
		get
		{
			return AudioManager._instance != null;
		}
	}

	// Token: 0x170002AA RID: 682
	// (get) Token: 0x0600126E RID: 4718 RVA: 0x0008C9B0 File Offset: 0x0008ABB0
	// (set) Token: 0x0600126F RID: 4719 RVA: 0x0008C9B8 File Offset: 0x0008ABB8
	public AudioManager.eSoundFolders DuckedFolders { get; private set; }

	// Token: 0x06001270 RID: 4720 RVA: 0x0008C9C4 File Offset: 0x0008ABC4
	public static void Initialize()
	{
		AudioManager._instance = null;
		if (AudioManager._instance == null)
		{
			AudioManager._instance = new AudioManager();
		}
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x0008C9E0 File Offset: 0x0008ABE0
	public void Shutdown()
	{
		this._levelEmitters.Clear();
		AudioManager._instance = null;
	}

	// Token: 0x06001272 RID: 4722 RVA: 0x0008C9F4 File Offset: 0x0008ABF4
	public void Update()
	{
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x0008C9F8 File Offset: 0x0008ABF8
	public void AddLevelEmitter(FusionAmbientEventTrigger emitter)
	{
		if (!this._levelEmitters.Contains(emitter))
		{
			this._levelEmitters.Add(emitter);
		}
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x0008CA18 File Offset: 0x0008AC18
	public void RemoveLevelEmitter(FusionAmbientEventTrigger emitter)
	{
		if (this._levelEmitters.Contains(emitter))
		{
			this._levelEmitters.Remove(emitter);
		}
	}

	// Token: 0x06001275 RID: 4725 RVA: 0x0008CA38 File Offset: 0x0008AC38
	public void StopAllLevelEmitters()
	{
		foreach (FusionAmbientEventTrigger fusionAmbientEventTrigger in this._levelEmitters)
		{
			fusionAmbientEventTrigger.StopPlaying();
		}
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x0008CAA0 File Offset: 0x0008ACA0
	public void SetUserVolume(AudioManager.eSoundFolders folders, float volume)
	{
		foreach (AudioManager.eSoundFolders eSoundFolders in this._soundFolders.Keys)
		{
			if ((folders & eSoundFolders) != (AudioManager.eSoundFolders)0)
			{
				this._soundFolders[eSoundFolders].UserSetVolume = volume;
			}
		}
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x0008CB20 File Offset: 0x0008AD20
	public void SetUserVolumeMute(AudioManager.eSoundFolders folders)
	{
		this.SetUserVolume(folders, 0f);
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x0008CB30 File Offset: 0x0008AD30
	public void RevertUserVolumeToDefault(AudioManager.eSoundFolders folders)
	{
		foreach (AudioManager.eSoundFolders eSoundFolders in this._soundFolders.Keys)
		{
			if ((folders & eSoundFolders) != (AudioManager.eSoundFolders)0)
			{
				this._soundFolders[eSoundFolders].ResetUserSettings();
			}
		}
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x0008CBB0 File Offset: 0x0008ADB0
	public void RevertVolumesToUserSetting()
	{
		foreach (AudioManager.eSoundFolders key in this._soundFolders.Keys)
		{
			this._soundFolders[key].DeltaVolume = 0f;
		}
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x0008CC2C File Offset: 0x0008AE2C
	public void Duck(AudioManager.eSoundFolders folders, float duckedAmount = 1f)
	{
		this.SetDeltaVolume(folders, -Mathf.Clamp01(duckedAmount), 1f);
		this.DuckedFolders |= folders;
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x0008CC5C File Offset: 0x0008AE5C
	public void UnDuck(AudioManager.eSoundFolders folders)
	{
		this.SetDeltaVolume(folders, 0f, 1f);
		this.DuckedFolders &= ~folders;
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x0008CC8C File Offset: 0x0008AE8C
	private void InitializeSoundFolders()
	{
		AudioManager.eSoundFolders[] array = (AudioManager.eSoundFolders[])Enum.GetValues(typeof(AudioManager.eSoundFolders));
		for (int i = 0; i < array.Length; i++)
		{
			this.MakeSoundFolderData(array[i]);
		}
	}

	// Token: 0x0600127D RID: 4733 RVA: 0x0008CCCC File Offset: 0x0008AECC
	private void SetDeltaVolume(AudioManager.eSoundFolders folders, float deltaVolume)
	{
		foreach (AudioManager.eSoundFolders eSoundFolders in this._soundFolders.Keys)
		{
			if ((folders & eSoundFolders) != (AudioManager.eSoundFolders)0)
			{
				this._soundFolders[eSoundFolders].DeltaVolume = deltaVolume;
			}
		}
	}

	// Token: 0x0600127E RID: 4734 RVA: 0x0008CD4C File Offset: 0x0008AF4C
	private void SetDeltaVolume(AudioManager.eSoundFolders folders, float deltaVolume, float time)
	{
		AudioManager.eSoundFolders folder;
		foreach (AudioManager.eSoundFolders folder2 in this._soundFolders.Keys)
		{
			folder = folder2;
			if ((folders & folder) != (AudioManager.eSoundFolders)0)
			{
				AudioManager.TweenedFolder tweenedFolder = this._tweenedFolders.Find((AudioManager.TweenedFolder test) => test.folder == this._soundFolders[folder]);
				if (tweenedFolder == null)
				{
					tweenedFolder = new AudioManager.TweenedFolder();
					tweenedFolder.folder = this._soundFolders[folder];
					this._tweenedFolders.Add(tweenedFolder);
				}
				tweenedFolder.targetDeltaVolume = deltaVolume;
				tweenedFolder.variationPerSecond = (deltaVolume - tweenedFolder.folder.DeltaVolume) / time;
			}
		}
		if (!this._isTweeningRunning)
		{
			Coroutines.Run(this.TweenVolumes());
		}
	}

	// Token: 0x0600127F RID: 4735 RVA: 0x0008CE4C File Offset: 0x0008B04C
	private IEnumerator TweenVolumes()
	{
		this._isTweeningRunning = true;
		int index = 0;
		while (this._tweenedFolders.Count > 0)
		{
			index = 0;
			while (index < this._tweenedFolders.Count)
			{
				AudioManager.TweenedFolder current = this._tweenedFolders[index];
				current.folder.DeltaVolume += current.variationPerSecond * UnityEngine.Time.deltaTime;
				if ((current.variationPerSecond > 0f && current.folder.DeltaVolume > current.targetDeltaVolume) || (current.variationPerSecond < 0f && current.folder.DeltaVolume < current.targetDeltaVolume))
				{
					current.folder.DeltaVolume = current.targetDeltaVolume;
					this._tweenedFolders.Remove(current);
				}
				else
				{
					index++;
				}
			}
			yield return null;
		}
		this._isTweeningRunning = false;
		yield break;
	}

	// Token: 0x06001280 RID: 4736 RVA: 0x0008CE68 File Offset: 0x0008B068
	private void MakeSoundFolderData(AudioManager.eSoundFolders folder)
	{
		GameObject gameObject = GameObject.Find(this.SoundFolderToScenePath(folder));
		if (gameObject == null)
		{
			return;
		}
		this._soundFolders[folder] = new AudioManager.SoundFolderData(gameObject.GetComponent<Fabric.Component>());
	}

	// Token: 0x06001281 RID: 4737 RVA: 0x0008CEA8 File Offset: 0x0008B0A8
	private string SoundFolderToScenePath(AudioManager.eSoundFolders folder)
	{
		switch (folder)
		{
		case AudioManager.eSoundFolders.Ambience:
			return "Audio/Ambience";
		case AudioManager.eSoundFolders.Music:
			return "Audio/Music";
		default:
			if (folder == AudioManager.eSoundFolders.UIMusic)
			{
				return "Audio/UIMusic";
			}
			if (folder == AudioManager.eSoundFolders.Dialogue)
			{
				return "Audio/Dialog";
			}
			if (folder != AudioManager.eSoundFolders.SectorMap)
			{
				return string.Empty;
			}
			return "Audio/SectorMap";
		case AudioManager.eSoundFolders.SFX:
			return "Audio/SFX";
		case AudioManager.eSoundFolders.UI:
			return "Audio/UI";
		}
	}

	// Token: 0x04000E53 RID: 3667
	public const AudioManager.eSoundFolders kAmbienceFolders = AudioManager.eSoundFolders.Ambience;

	// Token: 0x04000E54 RID: 3668
	public const AudioManager.eSoundFolders kMusicFolders = AudioManager.eSoundFolders.Music | AudioManager.eSoundFolders.UIMusic | AudioManager.eSoundFolders.SectorMap;

	// Token: 0x04000E55 RID: 3669
	public const AudioManager.eSoundFolders kSFXFolders = AudioManager.eSoundFolders.SFX | AudioManager.eSoundFolders.UI | AudioManager.eSoundFolders.Dialogue;

	// Token: 0x04000E56 RID: 3670
	private static AudioManager _instance;

	// Token: 0x04000E57 RID: 3671
	private Dictionary<AudioManager.eSoundFolders, AudioManager.SoundFolderData> _soundFolders = new Dictionary<AudioManager.eSoundFolders, AudioManager.SoundFolderData>();

	// Token: 0x04000E58 RID: 3672
	private List<AudioManager.TweenedFolder> _tweenedFolders = new List<AudioManager.TweenedFolder>();

	// Token: 0x04000E59 RID: 3673
	private bool _isTweeningRunning;

	// Token: 0x04000E5A RID: 3674
	private List<FusionAmbientEventTrigger> _levelEmitters;

	// Token: 0x0200021B RID: 539
	[Flags]
	public enum eSoundFolders
	{
		// Token: 0x04000E5D RID: 3677
		Ambience = 1,
		// Token: 0x04000E5E RID: 3678
		Music = 2,
		// Token: 0x04000E5F RID: 3679
		SFX = 4,
		// Token: 0x04000E60 RID: 3680
		UI = 8,
		// Token: 0x04000E61 RID: 3681
		UIMusic = 16,
		// Token: 0x04000E62 RID: 3682
		Dialogue = 32,
		// Token: 0x04000E63 RID: 3683
		SectorMap = 64
	}

	// Token: 0x0200021C RID: 540
	public enum eDungeonMusicLevel
	{
		// Token: 0x04000E65 RID: 3685
		Unknown = -1,
		// Token: 0x04000E66 RID: 3686
		Lo,
		// Token: 0x04000E67 RID: 3687
		Med,
		// Token: 0x04000E68 RID: 3688
		Hi
	}

	// Token: 0x0200021D RID: 541
	[System.Serializable]
	public class DuckingSetting
	{
		// Token: 0x06001283 RID: 4739 RVA: 0x0008CF40 File Offset: 0x0008B140
		public void Apply()
		{
			AudioManager.Instance.Duck(this.folders, this.duckingAmount);
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x0008CF58 File Offset: 0x0008B158
		public void Revert()
		{
			AudioManager.Instance.UnDuck(this.folders);
		}

		// Token: 0x04000E69 RID: 3689
		public AudioManager.eSoundFolders folders;

		// Token: 0x04000E6A RID: 3690
		public float duckingAmount = 1f;
	}

	// Token: 0x0200021E RID: 542
	private class SoundFolderData
	{
		// Token: 0x06001285 RID: 4741 RVA: 0x0008CF6C File Offset: 0x0008B16C
		public SoundFolderData(Fabric.Component audioComponent)
		{
			this.audioComponent = audioComponent;
			this.DefaultVolume = audioComponent.Volume;
			this._userSetVolume = audioComponent.Volume;
			this._deltaVolume = 0f;
			this.UpdateVolume();
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x0008CFB0 File Offset: 0x0008B1B0
		// (set) Token: 0x06001287 RID: 4743 RVA: 0x0008CFB8 File Offset: 0x0008B1B8
		public float DefaultVolume { get; private set; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06001288 RID: 4744 RVA: 0x0008CFC4 File Offset: 0x0008B1C4
		// (set) Token: 0x06001289 RID: 4745 RVA: 0x0008CFCC File Offset: 0x0008B1CC
		public float UserSetVolume
		{
			get
			{
				return this._userSetVolume;
			}
			set
			{
				if (value != this._userSetVolume)
				{
					this._userSetVolume = value;
					this.UpdateVolume();
				}
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x0008CFE8 File Offset: 0x0008B1E8
		// (set) Token: 0x0600128B RID: 4747 RVA: 0x0008CFF0 File Offset: 0x0008B1F0
		public float DeltaVolume
		{
			get
			{
				return this._deltaVolume;
			}
			set
			{
				if (value != this._deltaVolume)
				{
					this._deltaVolume = value;
					this.UpdateVolume();
				}
			}
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x0008D00C File Offset: 0x0008B20C
		public void ResetUserSettings()
		{
			this._userSetVolume = this.DefaultVolume;
			this.UpdateVolume();
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x0008D020 File Offset: 0x0008B220
		private void UpdateVolume()
		{
			if (this.audioComponent != null)
			{
				this.audioComponent.Volume = this._userSetVolume + this._deltaVolume;
			}
		}

		// Token: 0x04000E6B RID: 3691
		public Fabric.Component audioComponent;

		// Token: 0x04000E6C RID: 3692
		private float _userSetVolume;

		// Token: 0x04000E6D RID: 3693
		private float _deltaVolume;
	}

	// Token: 0x0200021F RID: 543
	private class TweenedFolder
	{
		// Token: 0x04000E6F RID: 3695
		public AudioManager.SoundFolderData folder;

		// Token: 0x04000E70 RID: 3696
		public float variationPerSecond;

		// Token: 0x04000E71 RID: 3697
		public float targetDeltaVolume;
	}
}
