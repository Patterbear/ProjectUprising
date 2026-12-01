using System;
using System.Collections.Generic;
using System.IO;
using EB;
using UnityEngine;

// Token: 0x02000B22 RID: 2850
public class UITextureAsync : UITexture
{
	// Token: 0x17000DD2 RID: 3538
	// (get) Token: 0x06005716 RID: 22294 RVA: 0x001C0B78 File Offset: 0x001BED78
	// (set) Token: 0x06005717 RID: 22295 RVA: 0x001C0B80 File Offset: 0x001BED80
	public bool IsTextureLoaded { get; private set; }

	// Token: 0x17000DD3 RID: 3539
	// (set) Token: 0x06005718 RID: 22296 RVA: 0x001C0B8C File Offset: 0x001BED8C
	private bool ShowPlaceholderSprite
	{
		set
		{
			if (this._cachedSpite != null)
			{
				this._cachedSpite.enabled = value;
			}
		}
	}

	// Token: 0x06005719 RID: 22297 RVA: 0x001C0BAC File Offset: 0x001BEDAC
	protected override void Awake()
	{
		base.Awake();
		if (Application.isPlaying)
		{
			this._cachedSpite = base.GetComponent<UISprite>();
			if (!string.IsNullOrEmpty(this.toLoadOnAwake))
			{
				this.LoadMainTexture(this.toLoadOnAwake);
			}
		}
	}

	// Token: 0x0600571A RID: 22298 RVA: 0x001C0BF4 File Offset: 0x001BEDF4
	public void OnDestroy()
	{
		this.CleanupTexture();
		this.mainTexture = null;
	}

	// Token: 0x0600571B RID: 22299 RVA: 0x001C0C04 File Offset: 0x001BEE04
	public void LoadMainTexture(string path)
	{
		this.loadingPath = path;
		if (!string.IsNullOrEmpty(path))
		{
			string cachedTexturePath = UITextureAsync.FixPathForResolution(path);
			this.ShowPlaceholderSprite = true;
			if (!string.IsNullOrEmpty(this._cachedTexturePath))
			{
				this.mainTexture = null;
				TexturePoolManager.Instance.ReleaseTexture(this._cachedTexturePath, false);
			}
			this._cachedTexturePath = cachedTexturePath;
			this.IsTextureLoaded = false;
			if (!TexturePoolManager.IsNetURL(this._cachedTexturePath))
			{
				string text = this._cachedTexturePath;
				string extension = Path.GetExtension(this._cachedTexturePath);
				if (!string.IsNullOrEmpty(extension))
				{
					text = text.Replace(extension, string.Empty);
				}
				Texture2D texture2D = FusionLoader.Load<Texture2D>(text, false, FusionLoader.ExtensionForString(extension));
				this.IsTextureLoaded = true;
				if (texture2D != null)
				{
					this.ShowPlaceholderSprite = false;
					base.mainTexture = texture2D;
					if (this.onTextureLoaded != null)
					{
						EventDelegate.Execute(this.onTextureLoaded);
					}
				}
				else
				{
					base.enabled = false;
					this.ShowPlaceholderSprite = true;
					if (this.onTextureFailedToLoad != null)
					{
						EventDelegate.Execute(this.onTextureFailedToLoad);
					}
				}
			}
			else
			{
				TexturePoolManager.Instance.LoadTexture(this._cachedTexturePath, this, SafeAction.Wrap<bool, string, Texture2D>(this, delegate(bool success, string textureName, Texture2D texture)
				{
					this.IsTextureLoaded = true;
					if (textureName != this._cachedTexturePath)
					{
						TexturePoolManager.Instance.ReleaseTexture(textureName, false);
						if (this.onTextureFailedToLoad != null)
						{
							EventDelegate.Execute(this.onTextureFailedToLoad);
						}
						return;
					}
					if (success && texture != null)
					{
						this.ShowPlaceholderSprite = false;
						base.mainTexture = texture;
						if (this.onTextureLoaded != null)
						{
							EventDelegate.Execute(this.onTextureLoaded);
						}
					}
					else
					{
						base.enabled = false;
						this.ShowPlaceholderSprite = true;
						if (this.onTextureFailedToLoad != null)
						{
							EventDelegate.Execute(this.onTextureFailedToLoad);
						}
					}
				}));
			}
		}
		else
		{
			this.IsTextureLoaded = true;
			DebugSystem.Log("Can't load a texture from an empty or invalid path", LogType.Warning);
		}
	}

	// Token: 0x0600571C RID: 22300 RVA: 0x001C0D50 File Offset: 0x001BEF50
	private static string FixPathForResolution(string path)
	{
		if (!GameEngine.UseHDAssets)
		{
			return path.Replace("/UI/", "/UI_SD/");
		}
		return path;
	}

	// Token: 0x0600571D RID: 22301 RVA: 0x001C0D70 File Offset: 0x001BEF70
	public static void PreloadTexture(string path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			string text = UITextureAsync.FixPathForResolution(path);
			string extension = Path.GetExtension(text);
			if (!string.IsNullOrEmpty(extension))
			{
				text = text.Replace(extension, string.Empty);
			}
			FusionLoader.Load<Texture2D>(text, false, FusionLoader.ExtensionForString(extension));
		}
	}

	// Token: 0x17000DD4 RID: 3540
	// (get) Token: 0x0600571E RID: 22302 RVA: 0x001C0DBC File Offset: 0x001BEFBC
	// (set) Token: 0x0600571F RID: 22303 RVA: 0x001C0DC4 File Offset: 0x001BEFC4
	public override Texture mainTexture
	{
		get
		{
			return base.mainTexture;
		}
		set
		{
			base.mainTexture = value;
			this.CleanupTexture();
		}
	}

	// Token: 0x06005720 RID: 22304 RVA: 0x001C0DD4 File Offset: 0x001BEFD4
	public void CleanupTexture()
	{
		if (this.mainTexture == null)
		{
			this.ShowPlaceholderSprite = true;
		}
		if (!string.IsNullOrEmpty(this._cachedTexturePath))
		{
			bool flag = this.evictOnDestroy || (this.evictOnDestroyLowMemory && (PerformanceManager.ObjectManagerPolicy == ObjectManager.ePolicy.SaveMemory || Assets.RequiresUnloadAssets()));
			TexturePoolManager.Instance.ReleaseTexture(this._cachedTexturePath, flag);
			if (flag)
			{
				UIDrawCall.ReleaseInactive();
			}
			this._cachedTexturePath = string.Empty;
		}
	}

	// Token: 0x04005BC7 RID: 23495
	public string toLoadOnAwake = string.Empty;

	// Token: 0x04005BC8 RID: 23496
	public bool evictOnDestroy;

	// Token: 0x04005BC9 RID: 23497
	public bool evictOnDestroyLowMemory;

	// Token: 0x04005BCA RID: 23498
	public List<EventDelegate> onTextureLoaded = new List<EventDelegate>();

	// Token: 0x04005BCB RID: 23499
	public List<EventDelegate> onTextureFailedToLoad = new List<EventDelegate>();

	// Token: 0x04005BCC RID: 23500
	private string _cachedTexturePath;

	// Token: 0x04005BCD RID: 23501
	private UISprite _cachedSpite;

	// Token: 0x04005BCE RID: 23502
	public string loadingPath = string.Empty;
}
