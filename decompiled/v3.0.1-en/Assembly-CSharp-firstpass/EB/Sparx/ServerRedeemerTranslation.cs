using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020004C1 RID: 1217
	public class ServerRedeemerTranslation : Dot.IDotListItem
	{
		// Token: 0x06001EA5 RID: 7845 RVA: 0x000807E8 File Offset: 0x0007E9E8
		public ServerRedeemerTranslation(Hashtable data = null)
		{
			this.Type = string.Empty;
			this.Data = string.Empty;
			this.Label = string.Empty;
			this.Description = string.Empty;
			this.BackgroundColour = Color.white;
			this.QuantityColour = Color.white;
			Hashtable data2 = null;
			if (data != null)
			{
				this.Type = Dot.String("type", data, string.Empty);
				if (string.IsNullOrEmpty(this.Type))
				{
					this.Type = Dot.String("t", data, string.Empty);
				}
				this.Data = Dot.String("data", data, string.Empty);
				if (string.IsNullOrEmpty(this.Data))
				{
					this.Data = Dot.String("n", data, string.Empty);
				}
				data2 = Dot.Object("texture", data, null);
				this.Label = Dot.String("label", data, string.Empty);
				this.Description = Dot.String("desc", data, string.Empty);
				this.BackgroundColour = Dot.Colour("bgc", data, Color.white);
				this.QuantityColour = Dot.Colour("qc", data, Color.white);
			}
			this.Texture = new ServerRedeemerTranslation.TranslatorTextureInfo(data2);
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x00080930 File Offset: 0x0007EB30
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Type) && !string.IsNullOrEmpty(this.Data) && this.Texture.IsValid && !string.IsNullOrEmpty(this.Label);
			}
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x00080980 File Offset: 0x0007EB80
		public override string ToString()
		{
			string text = string.Empty;
			text = text + "Type:" + this.Type + "\n";
			text = text + "Data:" + this.Data + "\n";
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"Valid:",
				this.IsValid,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"Texture:",
				this.Texture,
				"\n"
			});
			text = text + "Label:" + this.Label + "\n";
			text = text + "Description:" + this.Description + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"BackgroundColour:",
				this.BackgroundColour,
				"\n"
			});
			text2 = text;
			return string.Concat(new object[]
			{
				text2,
				"QuantityColour:",
				this.QuantityColour,
				"\n"
			});
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001EA8 RID: 7848 RVA: 0x00080AAC File Offset: 0x0007ECAC
		// (set) Token: 0x06001EA9 RID: 7849 RVA: 0x00080AB4 File Offset: 0x0007ECB4
		public string Type { get; private set; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001EAA RID: 7850 RVA: 0x00080AC0 File Offset: 0x0007ECC0
		// (set) Token: 0x06001EAB RID: 7851 RVA: 0x00080AC8 File Offset: 0x0007ECC8
		public string Data { get; private set; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001EAC RID: 7852 RVA: 0x00080AD4 File Offset: 0x0007ECD4
		// (set) Token: 0x06001EAD RID: 7853 RVA: 0x00080ADC File Offset: 0x0007ECDC
		public ServerRedeemerTranslation.TranslatorTextureInfo Texture { get; private set; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06001EAE RID: 7854 RVA: 0x00080AE8 File Offset: 0x0007ECE8
		// (set) Token: 0x06001EAF RID: 7855 RVA: 0x00080AF0 File Offset: 0x0007ECF0
		public string Label { get; private set; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x00080AFC File Offset: 0x0007ECFC
		// (set) Token: 0x06001EB1 RID: 7857 RVA: 0x00080B04 File Offset: 0x0007ED04
		public string Description { get; private set; }

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06001EB2 RID: 7858 RVA: 0x00080B10 File Offset: 0x0007ED10
		// (set) Token: 0x06001EB3 RID: 7859 RVA: 0x00080B18 File Offset: 0x0007ED18
		public Color BackgroundColour { get; private set; }

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001EB4 RID: 7860 RVA: 0x00080B24 File Offset: 0x0007ED24
		// (set) Token: 0x06001EB5 RID: 7861 RVA: 0x00080B2C File Offset: 0x0007ED2C
		public Color QuantityColour { get; private set; }

		// Token: 0x020004C2 RID: 1218
		public class TranslatorTextureInfo
		{
			// Token: 0x06001EB6 RID: 7862 RVA: 0x00080B38 File Offset: 0x0007ED38
			public TranslatorTextureInfo(Hashtable data = null)
			{
				this.GlobalTexture = string.Empty;
				this.TaggedTextures = new Dictionary<string, string>();
				if (data != null)
				{
					this.GlobalTexture = Dot.String("gbl", data, string.Empty);
					List<ServerRedeemerTranslation.TranslatorTextureInfo.TranslatorTaggedTexture> list = Dot.List<ServerRedeemerTranslation.TranslatorTextureInfo.TranslatorTaggedTexture>("tags", data, null, false);
					if (list != null)
					{
						foreach (ServerRedeemerTranslation.TranslatorTextureInfo.TranslatorTaggedTexture translatorTaggedTexture in list)
						{
							this.TaggedTextures.Add(translatorTaggedTexture.Tag, translatorTaggedTexture.Texture);
						}
					}
				}
			}

			// Token: 0x1700043B RID: 1083
			// (get) Token: 0x06001EB7 RID: 7863 RVA: 0x00080BF8 File Offset: 0x0007EDF8
			public bool IsValid
			{
				get
				{
					return !string.IsNullOrEmpty(this.GlobalTexture);
				}
			}

			// Token: 0x06001EB8 RID: 7864 RVA: 0x00080C08 File Offset: 0x0007EE08
			public override string ToString()
			{
				string text = string.Empty;
				text = text + this.GlobalTexture + "\nTags:\n";
				foreach (KeyValuePair<string, string> keyValuePair in this.TaggedTextures)
				{
					text += string.Format("{0}->{1}\n", keyValuePair.Key, keyValuePair.Value);
				}
				return text;
			}

			// Token: 0x1700043C RID: 1084
			// (get) Token: 0x06001EB9 RID: 7865 RVA: 0x00080CA0 File Offset: 0x0007EEA0
			// (set) Token: 0x06001EBA RID: 7866 RVA: 0x00080CA8 File Offset: 0x0007EEA8
			public string GlobalTexture { get; private set; }

			// Token: 0x1700043D RID: 1085
			// (get) Token: 0x06001EBB RID: 7867 RVA: 0x00080CB4 File Offset: 0x0007EEB4
			// (set) Token: 0x06001EBC RID: 7868 RVA: 0x00080CBC File Offset: 0x0007EEBC
			public Dictionary<string, string> TaggedTextures { get; private set; }

			// Token: 0x020004C3 RID: 1219
			private class TranslatorTaggedTexture : Dot.IDotListItem
			{
				// Token: 0x06001EBD RID: 7869 RVA: 0x00080CC8 File Offset: 0x0007EEC8
				public TranslatorTaggedTexture(Hashtable data = null)
				{
					this.Tag = string.Empty;
					this.Texture = string.Empty;
					if (data != null)
					{
						this.Tag = Dot.String("tag", data, string.Empty);
						this.Texture = Dot.String("texture", data, string.Empty);
					}
				}

				// Token: 0x1700043E RID: 1086
				// (get) Token: 0x06001EBE RID: 7870 RVA: 0x00080D24 File Offset: 0x0007EF24
				public bool IsValid
				{
					get
					{
						return !string.IsNullOrEmpty(this.Tag) && !string.IsNullOrEmpty(this.Texture);
					}
				}

				// Token: 0x1700043F RID: 1087
				// (get) Token: 0x06001EBF RID: 7871 RVA: 0x00080D54 File Offset: 0x0007EF54
				// (set) Token: 0x06001EC0 RID: 7872 RVA: 0x00080D5C File Offset: 0x0007EF5C
				public string Tag { get; private set; }

				// Token: 0x17000440 RID: 1088
				// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x00080D68 File Offset: 0x0007EF68
				// (set) Token: 0x06001EC2 RID: 7874 RVA: 0x00080D70 File Offset: 0x0007EF70
				public string Texture { get; private set; }
			}
		}
	}
}
