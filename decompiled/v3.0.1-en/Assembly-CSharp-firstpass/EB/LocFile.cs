using System;
using System.Collections;
using System.Collections.Generic;

namespace EB
{
	// Token: 0x02000370 RID: 880
	public class LocFile
	{
		// Token: 0x06001589 RID: 5513 RVA: 0x00059D94 File Offset: 0x00057F94
		public LocFile()
		{
			this._strings = new Dictionary<string, string>();
			this._status = new Dictionary<string, LocStatus>();
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x00059DB4 File Offset: 0x00057FB4
		public LocFile(Dictionary<string, string> values)
		{
			this._strings = values;
			this._status = new Dictionary<string, LocStatus>();
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x00059DD0 File Offset: 0x00057FD0
		public LocFile(Dictionary<string, string> values, Dictionary<string, LocStatus> status)
		{
			this._strings = values;
			this._status = status;
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x00059DE8 File Offset: 0x00057FE8
		public string NextId(string prefix)
		{
			int num = 1;
			string text;
			for (;;)
			{
				text = string.Format("ID_{0}_{1}", prefix, num).ToUpper();
				if (!this._strings.ContainsKey(text))
				{
					break;
				}
				num++;
			}
			return text;
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x00059E2C File Offset: 0x0005802C
		public void Add(string id, string value)
		{
			this._strings[id] = value;
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x00059E3C File Offset: 0x0005803C
		public LocStatus GetStatus(string id)
		{
			LocStatus result;
			if (this._status.TryGetValue(id, out result))
			{
				return result;
			}
			return LocStatus.Missing;
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x00059E60 File Offset: 0x00058060
		public bool Get(string id, out string result)
		{
			if (!this._strings.TryGetValue(id, out result))
			{
				result = string.Empty;
				return false;
			}
			return true;
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x00059E80 File Offset: 0x00058080
		public Hashtable Read(string data, Action<string, LocStatus, string, int> AddFunc = null)
		{
			Hashtable hashtable = new Hashtable();
			data = data.Replace("\r\n", "\n");
			string[] array = data.Split(new char[]
			{
				'\n'
			});
			foreach (string text in array)
			{
				if (text.Length <= 0 || text[0] != '#')
				{
					int num = text.IndexOf(',');
					if (num > 0)
					{
						string text2 = text.Substring(0, num);
						string text3 = text.Substring(num + 1);
						if (text2.StartsWith("ID_"))
						{
							string[] array3 = text2.Split(new char[]
							{
								'|'
							});
							text2 = array3[0];
							if (array3.Length > 1)
							{
								this._status[text2] = (LocStatus)((int)Enum.Parse(typeof(LocStatus), array3[1], true));
							}
							else
							{
								this._status[text2] = LocStatus.Source;
							}
							text3 = text3.Replace("\\n", "\n").Replace("\\t", "\t");
							this.Add(text2, text3);
							if (AddFunc != null)
							{
								string empty = string.Empty;
								int nullVariantTag = Localizer.NullVariantTag;
								Localizer.ExtractValueAndVariantTag(text3, out empty, out nullVariantTag);
								AddFunc(text2, this._status[text2], empty, nullVariantTag);
							}
							hashtable[text2] = text3;
						}
					}
				}
			}
			return hashtable;
		}

		// Token: 0x04000E45 RID: 3653
		private Dictionary<string, string> _strings;

		// Token: 0x04000E46 RID: 3654
		private Dictionary<string, LocStatus> _status;
	}
}
