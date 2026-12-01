using System;
using System.IO;

namespace EB
{
	// Token: 0x02000399 RID: 921
	public class Uri
	{
		// Token: 0x060016C1 RID: 5825 RVA: 0x0005F49C File Offset: 0x0005D69C
		public Uri(string url)
		{
			this.Parse(url);
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x0005F4B8 File Offset: 0x0005D6B8
		public Uri()
		{
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x0005F4F4 File Offset: 0x0005D6F4
		public static string Combine(string first, string second)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(first))
			{
				text = first.TrimEnd(Uri.kUriCombineTrimChars);
			}
			string text2 = string.Empty;
			if (!string.IsNullOrEmpty(second))
			{
				text2 = second.TrimStart(Uri.kUriCombineTrimChars);
			}
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				return first + "/" + second;
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				return text2;
			}
			return string.Empty;
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060016C5 RID: 5829 RVA: 0x0005F580 File Offset: 0x0005D780
		public string Protocol
		{
			get
			{
				return this.GetComponent(Uri.Component.Protocol, string.Empty);
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060016C6 RID: 5830 RVA: 0x0005F590 File Offset: 0x0005D790
		public string Scheme
		{
			get
			{
				return this.GetComponent(Uri.Component.Protocol, string.Empty);
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060016C7 RID: 5831 RVA: 0x0005F5A0 File Offset: 0x0005D7A0
		public string User
		{
			get
			{
				return this.GetComponent(Uri.Component.User, string.Empty);
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060016C8 RID: 5832 RVA: 0x0005F5B0 File Offset: 0x0005D7B0
		public string Password
		{
			get
			{
				return this.GetComponent(Uri.Component.Password, string.Empty);
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060016C9 RID: 5833 RVA: 0x0005F5C0 File Offset: 0x0005D7C0
		public string Host
		{
			get
			{
				return this.GetComponent(Uri.Component.Host, string.Empty);
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060016CA RID: 5834 RVA: 0x0005F5D0 File Offset: 0x0005D7D0
		public string Query
		{
			get
			{
				return this.GetComponent(Uri.Component.Query, string.Empty);
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x0005F5E0 File Offset: 0x0005D7E0
		public string Path
		{
			get
			{
				return this.GetComponent(Uri.Component.Path, "/");
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060016CC RID: 5836 RVA: 0x0005F5F0 File Offset: 0x0005D7F0
		public int Port
		{
			get
			{
				return int.Parse(this.GetComponent(Uri.Component.Port, this.GetDefaultPort().ToString()));
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x0005F618 File Offset: 0x0005D818
		public string HostAndPort
		{
			get
			{
				string text = this.Host;
				if (this.Port != this.GetDefaultPort())
				{
					text = text + ":" + this.Port;
				}
				return text;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x0005F658 File Offset: 0x0005D858
		public string PathAndQuery
		{
			get
			{
				string text = this.Path;
				if (!string.IsNullOrEmpty(this.Query))
				{
					text = text + '?' + this.Query;
				}
				return text;
			}
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x0005F694 File Offset: 0x0005D894
		public bool Parse(string url)
		{
			this.SetComponent(Uri.Component.Original, url);
			int num = url.IndexOf(':');
			if (num <= 0)
			{
				return false;
			}
			string value = url.Substring(0, num);
			this.SetComponent(Uri.Component.Protocol, value);
			url = url.Substring(num);
			if (!url.StartsWith("://"))
			{
				return false;
			}
			url = url.Substring(3);
			if (this.Scheme.Equals("file"))
			{
				num = url.IndexOf(":/");
				if (num > 0)
				{
					url = url.Substring(num + 1);
				}
			}
			int num2 = url.IndexOf('/');
			int num3 = url.IndexOf('@');
			if (num3 >= 0 && (num2 < 0 || num2 > num3))
			{
				string text = url.Substring(0, num3);
				url = url.Substring(num3 + 1);
				num = text.IndexOf(':');
				if (num >= 0)
				{
					this.SetComponent(Uri.Component.User, text.Substring(0, num));
					this.SetComponent(Uri.Component.User, text.Substring(num + 1));
				}
				else
				{
					this.SetComponent(Uri.Component.User, text);
				}
			}
			num = url.IndexOfAny(new char[]
			{
				'/',
				'?',
				':'
			});
			if (num < 0)
			{
				this.SetComponent(Uri.Component.Host, url);
			}
			else
			{
				this.SetComponent(Uri.Component.Host, url.Substring(0, num));
				char c = url[num];
				url = url.Substring(num + 1);
				if (c == ':')
				{
					num = url.IndexOfAny(new char[]
					{
						'/',
						'?'
					});
					string s = string.Empty;
					if (num < 0)
					{
						s = url;
						url = string.Empty;
					}
					else
					{
						s = url.Substring(0, num);
						url = url.Substring(num + 1);
					}
					int num4 = 0;
					if (!int.TryParse(s, out num4))
					{
						return false;
					}
					this.SetComponent(Uri.Component.Port, num4.ToString());
				}
				num = url.IndexOf('?');
				if (num < 0)
				{
					this.SetComponent(Uri.Component.Path, "/" + url);
				}
				else
				{
					this.SetComponent(Uri.Component.Path, "/" + url.Substring(0, num));
					this.SetComponent(Uri.Component.Query, url.Substring(num + 1));
				}
			}
			return true;
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x0005F8B8 File Offset: 0x0005DAB8
		public int GetDefaultPort()
		{
			string protocol = this.Protocol;
			switch (protocol)
			{
			case "http":
			case "ws":
				return 80;
			case "https":
			case "wss":
				return 443;
			case "ssh":
				return 22;
			case "ftp":
				return 21;
			}
			return 0;
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x0005F970 File Offset: 0x0005DB70
		public void Print()
		{
			for (int i = 0; i < this._components.Length; i++)
			{
				Debug.Log("Component {0}:{1}", new object[]
				{
					(Uri.Component)i,
					this._components[i]
				});
			}
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x0005F9BC File Offset: 0x0005DBBC
		public override string ToString()
		{
			string str = this.Protocol + "://";
			if (!string.IsNullOrEmpty(this.User))
			{
				str += this.User;
				if (!string.IsNullOrEmpty(this.Password))
				{
					str = str + ":" + this.Password;
				}
				str += "@";
			}
			str += this.HostAndPort;
			return str + this.PathAndQuery;
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x0005FA40 File Offset: 0x0005DC40
		public void SetComponent(Uri.Component c, string value)
		{
			this._components[(int)c] = value;
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x0005FA4C File Offset: 0x0005DC4C
		public string GetComponent(Uri.Component c, string def)
		{
			string text = this._components[(int)c];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return def;
		}

		// Token: 0x04000EBA RID: 3770
		public static char[] kUriCombineTrimChars = new char[]
		{
			System.IO.Path.DirectorySeparatorChar,
			System.IO.Path.AltDirectorySeparatorChar,
			System.IO.Path.VolumeSeparatorChar
		};

		// Token: 0x04000EBB RID: 3771
		private string[] _components = new string[8];

		// Token: 0x0200039A RID: 922
		public enum Component
		{
			// Token: 0x04000EBE RID: 3774
			Original,
			// Token: 0x04000EBF RID: 3775
			Protocol,
			// Token: 0x04000EC0 RID: 3776
			User,
			// Token: 0x04000EC1 RID: 3777
			Password,
			// Token: 0x04000EC2 RID: 3778
			Host,
			// Token: 0x04000EC3 RID: 3779
			Port,
			// Token: 0x04000EC4 RID: 3780
			Path,
			// Token: 0x04000EC5 RID: 3781
			Query,
			// Token: 0x04000EC6 RID: 3782
			Count
		}
	}
}
