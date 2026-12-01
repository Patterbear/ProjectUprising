using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200089B RID: 2203
	public class TitleData
	{
		// Token: 0x06004105 RID: 16645 RVA: 0x00157DC8 File Offset: 0x00155FC8
		public TitleData(Hashtable data)
		{
			this.Id = Dot.String("titleId", data, string.Empty);
			this.Text = Dot.Loc("displayText", data, string.Empty);
			this.InternalName = Dot.String("internalName", data, string.Empty);
			this.Description = Dot.Loc("description", data, string.Empty);
			this.Prefix = this.GetPrefix("#CHAR_NAME#");
			this.Suffix = this.GetSuffix("#CHAR_NAME#");
		}

		// Token: 0x06004106 RID: 16646 RVA: 0x00157E58 File Offset: 0x00156058
		public TitleData(string id, string text, string token, string internalName = null, string description = null)
		{
			this.Id = id;
			this.Text = text;
			this.InternalName = internalName;
			this.Description = description;
			this.Prefix = this.GetPrefix(token);
			this.Suffix = this.GetSuffix(token);
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06004107 RID: 16647 RVA: 0x00157EA4 File Offset: 0x001560A4
		// (set) Token: 0x06004108 RID: 16648 RVA: 0x00157EAC File Offset: 0x001560AC
		public string Id { get; private set; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06004109 RID: 16649 RVA: 0x00157EB8 File Offset: 0x001560B8
		// (set) Token: 0x0600410A RID: 16650 RVA: 0x00157EC0 File Offset: 0x001560C0
		public string Text { get; private set; }

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x0600410B RID: 16651 RVA: 0x00157ECC File Offset: 0x001560CC
		// (set) Token: 0x0600410C RID: 16652 RVA: 0x00157ED4 File Offset: 0x001560D4
		public string InternalName { get; private set; }

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x0600410D RID: 16653 RVA: 0x00157EE0 File Offset: 0x001560E0
		// (set) Token: 0x0600410E RID: 16654 RVA: 0x00157EE8 File Offset: 0x001560E8
		public string Description { get; private set; }

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x0600410F RID: 16655 RVA: 0x00157EF4 File Offset: 0x001560F4
		// (set) Token: 0x06004110 RID: 16656 RVA: 0x00157EFC File Offset: 0x001560FC
		public string Prefix { get; private set; }

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06004111 RID: 16657 RVA: 0x00157F08 File Offset: 0x00156108
		// (set) Token: 0x06004112 RID: 16658 RVA: 0x00157F10 File Offset: 0x00156110
		public string Suffix { get; private set; }

		// Token: 0x06004113 RID: 16659 RVA: 0x00157F1C File Offset: 0x0015611C
		private string GetPrefix(string token)
		{
			int num = this.Text.IndexOf(token);
			if (num > 0)
			{
				return this.Text.Remove(num);
			}
			return string.Empty;
		}

		// Token: 0x06004114 RID: 16660 RVA: 0x00157F50 File Offset: 0x00156150
		private string GetSuffix(string token)
		{
			int num = this.Text.IndexOf(token);
			if (num >= 0)
			{
				return this.Text.Remove(0, num + token.Length);
			}
			return string.Empty;
		}
	}
}
