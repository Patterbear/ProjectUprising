using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Newtonsoft.Json;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020007FA RID: 2042
	public class FusionCatalogReader : IFusionCatalogReader
	{
		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06003ACC RID: 15052 RVA: 0x0014A23C File Offset: 0x0014843C
		public virtual string CatalogName
		{
			get
			{
				return "FusionCatalogReader";
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06003ACD RID: 15053 RVA: 0x0014A244 File Offset: 0x00148444
		// (set) Token: 0x06003ACE RID: 15054 RVA: 0x0014A248 File Offset: 0x00148448
		protected virtual object ObjectToSave
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06003ACF RID: 15055 RVA: 0x0014A24C File Offset: 0x0014844C
		// (set) Token: 0x06003AD0 RID: 15056 RVA: 0x0014A254 File Offset: 0x00148454
		public string DataHash { get; set; }

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06003AD1 RID: 15057 RVA: 0x0014A260 File Offset: 0x00148460
		public string CachedDataHash
		{
			get
			{
				return PlayerPrefs.GetString(this.CatalogName);
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06003AD2 RID: 15058 RVA: 0x0014A270 File Offset: 0x00148470
		public bool UsingCachedData
		{
			get
			{
				return this.DataHash == this.CachedDataHash;
			}
		}

		// Token: 0x06003AD3 RID: 15059 RVA: 0x0014A284 File Offset: 0x00148484
		public void DumpCachedData()
		{
			PlayerPrefs.SetString(this.CatalogName, "0");
			PlayerPrefs.Save();
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06003AD4 RID: 15060 RVA: 0x0014A29C File Offset: 0x0014849C
		// (set) Token: 0x06003AD5 RID: 15061 RVA: 0x0014A2A4 File Offset: 0x001484A4
		public bool IsLoaded { get; set; }

		// Token: 0x06003AD6 RID: 15062 RVA: 0x0014A2B0 File Offset: 0x001484B0
		public virtual void ParseJSON(JsonTextReader jsonTextReader)
		{
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06003AD7 RID: 15063 RVA: 0x0014A2B4 File Offset: 0x001484B4
		protected string SavePath
		{
			get
			{
				return Path.Combine(DriveInfo.persistentDataPath, this.CatalogName);
			}
		}

		// Token: 0x06003AD8 RID: 15064 RVA: 0x0014A2C8 File Offset: 0x001484C8
		public virtual void Save()
		{
			FileStream fileStream = null;
			try
			{
				fileStream = File.Create(this.SavePath);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Serialize(fileStream, this.ObjectToSave);
				PlayerPrefs.SetString(this.CatalogName, this.DataHash);
			}
			catch (Exception ex)
			{
				DebugSystem.LogError(string.Format("[{0}] Exception saving catalog: {1}", this.CatalogName, ex.ToString()));
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x0014A370 File Offset: 0x00148570
		public virtual bool Load()
		{
			FileStream fileStream = null;
			bool result;
			try
			{
				fileStream = File.Open(this.SavePath, FileMode.Open);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				this.ObjectToSave = binaryFormatter.Deserialize(fileStream);
				result = true;
			}
			catch (Exception ex)
			{
				DebugSystem.LogError(string.Format("[{0}] Exception loading catalog: {1}", this.CatalogName, ex.ToString()));
				result = false;
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
			return result;
		}
	}
}
