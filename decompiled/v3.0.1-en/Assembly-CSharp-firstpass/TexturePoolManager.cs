using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Collections;
using EB.FileSystem;
using UnityEngine;

// Token: 0x0200038F RID: 911
public class TexturePoolManager : MonoBehaviour
{
	// Token: 0x1700024B RID: 587
	// (get) Token: 0x06001685 RID: 5765 RVA: 0x0005E8EC File Offset: 0x0005CAEC
	public static TexturePoolManager Instance
	{
		get
		{
			return TexturePoolManager._this;
		}
	}

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x06001686 RID: 5766 RVA: 0x0005E8F4 File Offset: 0x0005CAF4
	// (set) Token: 0x06001687 RID: 5767 RVA: 0x0005E8FC File Offset: 0x0005CAFC
	public bool DisplayPoolSize { get; set; }

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x06001688 RID: 5768 RVA: 0x0005E908 File Offset: 0x0005CB08
	// (set) Token: 0x06001689 RID: 5769 RVA: 0x0005E910 File Offset: 0x0005CB10
	public int TexturePoolMemoryUsed { get; private set; }

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x0600168A RID: 5770 RVA: 0x0005E91C File Offset: 0x0005CB1C
	// (set) Token: 0x0600168B RID: 5771 RVA: 0x0005E924 File Offset: 0x0005CB24
	public int DeadTexturePoolMemoryUsed { get; private set; }

	// Token: 0x0600168C RID: 5772 RVA: 0x0005E930 File Offset: 0x0005CB30
	private void Awake()
	{
		TexturePoolManager._this = this;
	}

	// Token: 0x0600168D RID: 5773 RVA: 0x0005E938 File Offset: 0x0005CB38
	public override string ToString()
	{
		string text = string.Empty;
		for (int i = 0; i < this._all.Count; i++)
		{
			TexturePoolManager.TextureInfo textureInfo = this._all[i];
			text += string.Format("{0} x{1} ({2})\n", textureInfo.textureName, textureInfo.refCount, textureInfo.size);
		}
		return text;
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x0005E9A4 File Offset: 0x0005CBA4
	private void Start()
	{
		for (int i = 0; i < TexturePoolManager.kRetryIntervals; i++)
		{
			this._waits.Add(new WaitForSeconds(0.5f * (float)i));
		}
		base.StartCoroutine(this.UpdateTexturePoolManager());
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x0005E9EC File Offset: 0x0005CBEC
	private IEnumerator UpdateTexturePoolManager()
	{
		WaitForEndOfFrame wait = new WaitForEndOfFrame();
		for (;;)
		{
			if (this._loads.Count > 0 && this._concurrentRequests < TexturePoolManager.kMaxConcurrentRequests)
			{
				string textureName = this._loads.Dequeue();
				TexturePoolManager.TextureInfo info = this.GetTextureInfo(textureName);
				if (info != null && info.texture == null)
				{
					this._concurrentRequests++;
					base.StartCoroutine(this.ProcessNextTexture(info, false));
				}
			}
			if (this._loadsNet.Count > 0 && this._concurrentNetRequests < TexturePoolManager.kMaxConcurrentRequests)
			{
				string textureName2 = this._loadsNet.Dequeue();
				TexturePoolManager.TextureInfo info2 = this.GetTextureInfo(textureName2);
				if (info2 != null && info2.texture == null)
				{
					this._concurrentNetRequests++;
					base.StartCoroutine(this.ProcessNextTexture(info2, true));
				}
			}
			yield return wait;
		}
		yield break;
	}

	// Token: 0x06001690 RID: 5776 RVA: 0x0005EA08 File Offset: 0x0005CC08
	private TexturePoolManager.TextureInfo GetTextureInfo(string textureName)
	{
		for (int i = 0; i < this._all.Count; i++)
		{
			TexturePoolManager.TextureInfo textureInfo = this._all[i];
			if (textureInfo.textureName == textureName)
			{
				return textureInfo;
			}
		}
		return null;
	}

	// Token: 0x06001691 RID: 5777 RVA: 0x0005EA54 File Offset: 0x0005CC54
	private void Print()
	{
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x0005EA58 File Offset: 0x0005CC58
	private bool Evict(bool forceEvict, string nextTextureToLoad = "")
	{
		if (TexturePoolManager.kDeadTexturePoolWarning > TexturePoolManager.kDeadTexturePoolSize)
		{
			TexturePoolManager.kDeadTexturePoolWarning = TexturePoolManager.kDeadTexturePoolSize;
		}
		List<TexturePoolManager.TextureInfo> list = new List<TexturePoolManager.TextureInfo>();
		this.TexturePoolMemoryUsed = 0;
		this.DeadTexturePoolMemoryUsed = 0;
		for (int i = 0; i < this._all.Count; i++)
		{
			TexturePoolManager.TextureInfo textureInfo = this._all[i];
			this.TexturePoolMemoryUsed += textureInfo.size;
			if (textureInfo.refCount <= 0 && textureInfo.textureName != nextTextureToLoad)
			{
				this.DeadTexturePoolMemoryUsed += textureInfo.size;
				list.Add(textureInfo);
			}
		}
		if (this.DeadTexturePoolMemoryUsed >= TexturePoolManager.kDeadTexturePoolWarning || forceEvict)
		{
			if (this.DeadTexturePoolMemoryUsed >= TexturePoolManager.kDeadTexturePoolSize || forceEvict)
			{
				if (this.OnTexturePoolEviction != null)
				{
					this.OnTexturePoolEviction(TexturePoolManager.kDeadTexturePoolSize, this.DeadTexturePoolMemoryUsed);
				}
				for (int j = 0; j < list.Count; j++)
				{
					TexturePoolManager.TextureInfo textureInfo2 = list[j];
					if (TexturePoolManager.kDestroyTextureOnEviction && textureInfo2.successfullyLoaded)
					{
						if (textureInfo2.source == TexturePoolManager.TextureInfo.eTextureSource.Resources)
						{
							Assets.Unload(textureInfo2.texture);
						}
						else
						{
							UnityEngine.Object.Destroy(textureInfo2.texture);
						}
					}
					this._all.Remove(textureInfo2);
				}
				Assets.UnloadUnusedAssets();
				return true;
			}
			if (this.OnTexturePoolMemoryWarning != null)
			{
				this.OnTexturePoolMemoryWarning(TexturePoolManager.kDeadTexturePoolSize, this.DeadTexturePoolMemoryUsed);
			}
		}
		return false;
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x0005EBEC File Offset: 0x0005CDEC
	public static bool IsNetURL(string text)
	{
		return text.StartsWith("http://") || text.StartsWith("https://");
	}

	// Token: 0x06001694 RID: 5780 RVA: 0x0005EC0C File Offset: 0x0005CE0C
	public static string GetUrl(string texture)
	{
		if (texture.StartsWith("http://") || texture.StartsWith("https://") || texture.StartsWith("file://"))
		{
			return texture;
		}
		return Manager.Instance.GetUrl(texture, (FindOptions)3);
	}

	// Token: 0x06001695 RID: 5781 RVA: 0x0005EC58 File Offset: 0x0005CE58
	private IEnumerator ProcessNextTexture(TexturePoolManager.TextureInfo info, bool isNet)
	{
		string url = TexturePoolManager.GetUrl(info.textureName);
		string extension = Path.GetExtension(info.textureName);
		if (string.IsNullOrEmpty(url) && info.textureName.StartsWith("Bundles/"))
		{
			string strippedPath = info.textureName.Replace("Bundles/", string.Empty);
			string pathWithoutExtension = (!string.IsNullOrEmpty(extension)) ? strippedPath.Replace(extension, string.Empty) : strippedPath;
			url = TexturePoolManager.GetUrl(pathWithoutExtension);
		}
		if (string.IsNullOrEmpty(url))
		{
			if (isNet)
			{
				this._concurrentNetRequests--;
			}
			else
			{
				this._concurrentRequests--;
			}
			info.DoCallbacks();
			yield break;
		}
		this.Evict(false, string.Empty);
		WWW textureLoader = null;
		bool disposable = true;
		if (url != null && url.Contains("://"))
		{
			for (int i = 0; i < TexturePoolManager.kRetryIntervals; i++)
			{
				textureLoader = Cache.LoadFromCacheOrDownload(url, out disposable);
				if (textureLoader == null)
				{
					break;
				}
				yield return textureLoader;
				if (string.IsNullOrEmpty(textureLoader.error))
				{
					break;
				}
				if (url.StartsWith("file://"))
				{
					break;
				}
				EB.Debug.LogWarning("COULD NOT FIND TEXTURE: " + url, new object[0]);
				yield return new WaitForSeconds(0.5f * (float)i);
			}
		}
		if (textureLoader != null && string.IsNullOrEmpty(textureLoader.error))
		{
			Texture2D texture = textureLoader.textureNonReadable;
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.name = info.textureName;
			if (textureLoader.url.StartsWith("file://"))
			{
				info.source = TexturePoolManager.TextureInfo.eTextureSource.Resources;
			}
			info.successfullyLoaded = true;
			int imageCost = texture.width * texture.height * ((texture.format != TextureFormat.ARGB32) ? 3 : 4);
			info.SetTexture(texture, imageCost);
			info.DoCallbacks();
		}
		else if (textureLoader != null && (textureLoader.url.StartsWith("http://") || textureLoader.url.StartsWith("https://")))
		{
			info.successfullyLoaded = false;
			info.SetTexture(null, 0);
			info.DoCallbacks();
		}
		else
		{
			string strippedPath2 = (!string.IsNullOrEmpty(extension)) ? info.textureName.Replace(extension, string.Empty) : info.textureName;
			Texture2D texture2 = Resources.Load(strippedPath2) as Texture2D;
			info.SetTexture(texture2, 0);
			if (info.texture == null)
			{
				EB.Debug.LogWarning("Texture not found at '{0}' or '{1}'", new object[]
				{
					info.textureName,
					strippedPath2
				});
			}
			else
			{
				info.texture.wrapMode = TextureWrapMode.Clamp;
				info.texture.name = info.textureName;
				info.source = TexturePoolManager.TextureInfo.eTextureSource.Resources;
				info.successfullyLoaded = true;
			}
			info.DoCallbacks();
		}
		if (textureLoader != null)
		{
			if (disposable)
			{
				textureLoader.Dispose();
			}
			else
			{
				Cache.DisposeOnComplete(textureLoader);
			}
		}
		if (isNet)
		{
			this._concurrentNetRequests--;
		}
		else
		{
			this._concurrentRequests--;
		}
		yield break;
	}

	// Token: 0x06001696 RID: 5782 RVA: 0x0005EC90 File Offset: 0x0005CE90
	public bool ForceEvict()
	{
		return this.Evict(true, string.Empty);
	}

	// Token: 0x06001697 RID: 5783 RVA: 0x0005ECA0 File Offset: 0x0005CEA0
	public void ClearPool(bool forceGarbageCollect = false)
	{
		if (TexturePoolManager.kDestroyTextureOnEviction)
		{
			for (int i = 0; i < this._all.Count; i++)
			{
				TexturePoolManager.TextureInfo textureInfo = this._all[i];
				if (textureInfo.source == TexturePoolManager.TextureInfo.eTextureSource.Resources)
				{
					Assets.Unload(textureInfo.texture);
				}
				else
				{
					UnityEngine.Object.Destroy(textureInfo.texture);
				}
			}
		}
		this.DeadTexturePoolMemoryUsed = 0;
		this.TexturePoolMemoryUsed = 0;
		this._all.Clear();
		if (forceGarbageCollect && Assets.RequiresUnloadAssets())
		{
			Assets.UnloadUnusedAssets();
		}
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x0005ED38 File Offset: 0x0005CF38
	public void ReleaseTexture(string textureName, bool forceEvict = false)
	{
		if (string.IsNullOrEmpty(textureName))
		{
			return;
		}
		TexturePoolManager.TextureInfo textureInfo = this.GetTextureInfo(textureName);
		if (textureInfo != null)
		{
			textureInfo.refCount--;
		}
		if (forceEvict)
		{
			this.Evict(forceEvict, string.Empty);
		}
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x0005ED80 File Offset: 0x0005CF80
	public void LoadTexture(string textureName, MonoBehaviour obj, EB.Action<bool, string, Texture2D> cb)
	{
		this.LoadTexture(textureName, SafeAction.Wrap<bool, string, Texture2D>(obj, cb));
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x0005ED90 File Offset: 0x0005CF90
	private void LoadTexture(string textureName, EB.Action<bool, string, Texture2D> cb)
	{
		if (string.IsNullOrEmpty(textureName))
		{
			EB.Debug.LogWarning("Attempt to load empty texture.", new object[0]);
			return;
		}
		TexturePoolManager.TextureInfo textureInfo = this.GetTextureInfo(textureName);
		if (textureInfo != null)
		{
			textureInfo.refCount++;
			textureInfo.time = UnityEngine.Time.realtimeSinceStartup;
			if (textureInfo.texture != null)
			{
				if (cb != null)
				{
					cb(textureInfo.successfullyLoaded, textureName, textureInfo.texture);
				}
			}
			else
			{
				textureInfo.callbacks.Add(cb);
				if (TexturePoolManager.IsNetURL(textureName))
				{
					this._loadsNet.Add(textureName);
				}
				else
				{
					this._loads.Add(textureName);
				}
			}
			return;
		}
		textureInfo = new TexturePoolManager.TextureInfo();
		textureInfo.textureName = textureName;
		textureInfo.refCount = 1;
		textureInfo.time = UnityEngine.Time.realtimeSinceStartup;
		textureInfo.callbacks.Add(cb);
		this._all.Add(textureInfo);
		if (TexturePoolManager.IsNetURL(textureName))
		{
			this._loadsNet.Add(textureName);
		}
		else
		{
			this._loads.Add(textureName);
		}
	}

	// Token: 0x04000E93 RID: 3731
	private static TexturePoolManager _this;

	// Token: 0x04000E94 RID: 3732
	public EB.Action<int, int> OnTexturePoolMemoryWarning;

	// Token: 0x04000E95 RID: 3733
	public EB.Action<int, int> OnTexturePoolEviction;

	// Token: 0x04000E96 RID: 3734
	public static int kMaxConcurrentRequests = 4;

	// Token: 0x04000E97 RID: 3735
	private int _concurrentRequests;

	// Token: 0x04000E98 RID: 3736
	private int _concurrentNetRequests;

	// Token: 0x04000E99 RID: 3737
	public static int kRetryIntervals = 5;

	// Token: 0x04000E9A RID: 3738
	public static bool kDestroyTextureOnEviction;

	// Token: 0x04000E9B RID: 3739
	public static int kDeadTexturePoolSize = 8388608;

	// Token: 0x04000E9C RID: 3740
	public static int kDeadTexturePoolWarning = 5242880;

	// Token: 0x04000E9D RID: 3741
	private List<TexturePoolManager.TextureInfo> _all = new List<TexturePoolManager.TextureInfo>();

	// Token: 0x04000E9E RID: 3742
	private EB.Collections.Queue<string> _loads = new EB.Collections.Queue<string>();

	// Token: 0x04000E9F RID: 3743
	private EB.Collections.Queue<string> _loadsNet = new EB.Collections.Queue<string>();

	// Token: 0x04000EA0 RID: 3744
	private List<WaitForSeconds> _waits = new List<WaitForSeconds>(TexturePoolManager.kRetryIntervals);

	// Token: 0x02000390 RID: 912
	public class TextureInfo
	{
		// Token: 0x0600169C RID: 5788 RVA: 0x0005EEC0 File Offset: 0x0005D0C0
		public void SetTexture(Texture2D texture, int size = 0)
		{
			this._texture = texture;
			this._size = size;
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600169D RID: 5789 RVA: 0x0005EED0 File Offset: 0x0005D0D0
		public Texture2D texture
		{
			get
			{
				return this._texture;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600169E RID: 5790 RVA: 0x0005EED8 File Offset: 0x0005D0D8
		public int size
		{
			get
			{
				if (this._size != 0)
				{
					return this._size;
				}
				if (this.texture != null)
				{
					return this.texture.width * this.texture.height;
				}
				return 0;
			}
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x0005EF24 File Offset: 0x0005D124
		public void DoCallbacks()
		{
			while (this.callbacks.Count > 0)
			{
				EB.Action<bool, string, Texture2D> action = this.callbacks[this.callbacks.Count - 1];
				this.callbacks.RemoveAt(this.callbacks.Count - 1);
				if (action != null)
				{
					action(this.successfullyLoaded, this.textureName, this.texture);
				}
			}
		}

		// Token: 0x04000EA4 RID: 3748
		public bool successfullyLoaded;

		// Token: 0x04000EA5 RID: 3749
		public string textureName;

		// Token: 0x04000EA6 RID: 3750
		public float time;

		// Token: 0x04000EA7 RID: 3751
		public List<EB.Action<bool, string, Texture2D>> callbacks = new List<EB.Action<bool, string, Texture2D>>();

		// Token: 0x04000EA8 RID: 3752
		public int refCount;

		// Token: 0x04000EA9 RID: 3753
		public TexturePoolManager.TextureInfo.eTextureSource source = TexturePoolManager.TextureInfo.eTextureSource.Other;

		// Token: 0x04000EAA RID: 3754
		private Texture2D _texture;

		// Token: 0x04000EAB RID: 3755
		private int _size;

		// Token: 0x02000391 RID: 913
		public enum eTextureSource
		{
			// Token: 0x04000EAD RID: 3757
			Resources,
			// Token: 0x04000EAE RID: 3758
			Other
		}
	}
}
