using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.FileSystem
{
	// Token: 0x0200035E RID: 862
	public class Manager
	{
		// Token: 0x06001526 RID: 5414 RVA: 0x00056F00 File Offset: 0x00055100
		private Manager()
		{
			HttpDriver driver = new HttpDriver();
			this.AddDriver(driver);
			FileDriver fileDriver = new FileDriver();
			this.AddDriver(fileDriver);
			this.AddSearchPath(fileDriver.Name, SearchOrder.First);
			ZipDriver zipDriver = new ZipDriver();
			this.AddDriver(zipDriver);
			this.AddSearchPath(zipDriver.Name, SearchOrder.First);
			PackDriver packDriver = new PackDriver();
			this.AddDriver(packDriver);
			this.AddSearchPath(packDriver.Name, SearchOrder.First);
		}

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06001528 RID: 5416 RVA: 0x00056F90 File Offset: 0x00055190
		// (remove) Token: 0x06001529 RID: 5417 RVA: 0x00056FAC File Offset: 0x000551AC
		public event Action<Error> OnFatalError;

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x00056FC8 File Offset: 0x000551C8
		// (set) Token: 0x0600152B RID: 5419 RVA: 0x00056FD0 File Offset: 0x000551D0
		public static Manager Instance { get; private set; } = new Manager();

		// Token: 0x0600152C RID: 5420 RVA: 0x00056FD8 File Offset: 0x000551D8
		public void AddDriver(Driver driver)
		{
			this._drivers.Add(driver.Name, driver);
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x00056FEC File Offset: 0x000551EC
		public void AddSearchPath(string name, SearchOrder order)
		{
			if (this.GetDriver(name) == null)
			{
				Debug.LogError("Invalid search path: " + name, new object[0]);
				return;
			}
			if (order == SearchOrder.First)
			{
				this._search.Insert(0, name);
			}
			else
			{
				this._search.Add(name);
			}
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x00057044 File Offset: 0x00055244
		public Driver GetDriver(string driverName)
		{
			Driver result = null;
			if (!this._drivers.TryGetValue(driverName, out result))
			{
				Debug.LogWarning("EB.FileSystem:  unknown driver: " + driverName, new object[0]);
			}
			return result;
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x00057080 File Offset: 0x00055280
		public T GetDriver<T>() where T : Driver
		{
			foreach (Driver driver in this._drivers.Values)
			{
				if (driver is T)
				{
					return (T)((object)driver);
				}
			}
			return default(T);
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x00057108 File Offset: 0x00055308
		public Driver Find(string filename, out string url, FindOptions options = FindOptions.None)
		{
			url = string.Empty;
			Uri uri = new Uri();
			if (uri.Parse(filename))
			{
				Driver driver = this.GetDriver(uri.Scheme);
				if (driver != null && driver.Exists(filename, out url, options))
				{
					return driver;
				}
			}
			foreach (string driverName in this._search)
			{
				Driver driver2 = this.GetDriver(driverName);
				if (driver2.Exists(filename, out url, options))
				{
					return driver2;
				}
			}
			if (Flag.IsSet<FindOptions>(options, FindOptions.Required))
			{
				Manager.FatalError(Error.Missing);
			}
			return null;
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x000571DC File Offset: 0x000553DC
		public string GetUrl(string filename, FindOptions options = FindOptions.None)
		{
			string text = string.Empty;
			if (this.Find(filename, out text, options) != null)
			{
				text = text.Replace('\\', '/');
				return text;
			}
			return string.Empty;
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x00057210 File Offset: 0x00055410
		public WWW GetWWW(string filename, FindOptions options = FindOptions.None)
		{
			string url = this.GetUrl(filename, options);
			if (!string.IsNullOrEmpty(url))
			{
				return new WWW(url);
			}
			return null;
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x0005723C File Offset: 0x0005543C
		public static string StripScheme(string filename)
		{
			Uri uri = new Uri();
			if (uri.Parse(filename))
			{
				return uri.Path;
			}
			return filename;
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x00057264 File Offset: 0x00055464
		public static void FatalError(Error err)
		{
			Debug.LogError("Filesystem Fatal Error! " + err, new object[0]);
			if (Manager.Instance.OnFatalError != null)
			{
				Manager.Instance.OnFatalError(err);
			}
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x000572AC File Offset: 0x000554AC
		public static void Log(string fmt, params object[] args)
		{
		}

		// Token: 0x04000DBF RID: 3519
		private Dictionary<string, Driver> _drivers = new Dictionary<string, Driver>();

		// Token: 0x04000DC0 RID: 3520
		private List<string> _search = new List<string>();
	}
}
