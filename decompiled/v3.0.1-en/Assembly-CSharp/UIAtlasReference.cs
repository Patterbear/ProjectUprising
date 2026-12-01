using System;
using System.IO;
using EB;
using UnityEngine;

// Token: 0x02000B10 RID: 2832
public class UIAtlasReference : UIAtlas
{
	// Token: 0x060056C5 RID: 22213 RVA: 0x001BF3C4 File Offset: 0x001BD5C4
	private void OnDestroy()
	{
		if (this._replacementAtlas != null)
		{
			Assets.Unload(this._replacementAtlas);
		}
	}

	// Token: 0x17000DCB RID: 3531
	// (get) Token: 0x060056C6 RID: 22214 RVA: 0x001BF3E4 File Offset: 0x001BD5E4
	// (set) Token: 0x060056C7 RID: 22215 RVA: 0x001BF404 File Offset: 0x001BD604
	public override UIAtlas replacement
	{
		get
		{
			if (this._replacementAtlas == null)
			{
				this.LoadAtlas();
			}
			return this._replacementAtlas;
		}
		set
		{
			UIAtlas uiatlas = value;
			if (uiatlas == this)
			{
				uiatlas = null;
			}
			if (this._replacementAtlas != uiatlas)
			{
				if (uiatlas != null && uiatlas.replacement == this)
				{
					uiatlas.replacement = null;
				}
				if (this._replacementAtlas != null)
				{
					base.MarkAsChanged();
				}
				this._replacementAtlas = uiatlas;
				base.MarkAsChanged();
			}
		}
	}

	// Token: 0x060056C8 RID: 22216 RVA: 0x001BF47C File Offset: 0x001BD67C
	private void LoadAtlas()
	{
		if (this._replacementAtlas == null)
		{
			string text = (!GameEngine.UseHDAssets) ? this.SDAtlasRef.fileName : this.HDAtlasRef.fileName;
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Replace(Path.GetExtension(text), string.Empty);
				UIAtlas uiatlas = Assets.Load<UIAtlas>(text);
				if (uiatlas != null)
				{
					this.replacement = uiatlas;
					DebugSystem.Log("Loaded atlas " + uiatlas.name, "UIAtlasReference", LogType.Log);
				}
			}
		}
	}

	// Token: 0x04005B83 RID: 23427
	public ResourcesReference HDAtlasRef;

	// Token: 0x04005B84 RID: 23428
	public ResourcesReference SDAtlasRef;

	// Token: 0x04005B85 RID: 23429
	private UIAtlas _replacementAtlas;
}
