using System;

namespace EB.Sparx
{
	// Token: 0x020005F8 RID: 1528
	public class FacebookUser
	{
		// Token: 0x06002A6E RID: 10862 RVA: 0x000ABA74 File Offset: 0x000A9C74
		public FacebookUser(string fbId)
		{
			this.FacebookId = fbId;
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06002A6F RID: 10863 RVA: 0x000ABA84 File Offset: 0x000A9C84
		// (set) Token: 0x06002A70 RID: 10864 RVA: 0x000ABA8C File Offset: 0x000A9C8C
		public Id UserId { get; private set; }

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06002A71 RID: 10865 RVA: 0x000ABA98 File Offset: 0x000A9C98
		// (set) Token: 0x06002A72 RID: 10866 RVA: 0x000ABAA0 File Offset: 0x000A9CA0
		public string FacebookId { get; private set; }

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06002A73 RID: 10867 RVA: 0x000ABAAC File Offset: 0x000A9CAC
		// (set) Token: 0x06002A74 RID: 10868 RVA: 0x000ABAB4 File Offset: 0x000A9CB4
		public string FirstName { get; private set; }

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06002A75 RID: 10869 RVA: 0x000ABAC0 File Offset: 0x000A9CC0
		// (set) Token: 0x06002A76 RID: 10870 RVA: 0x000ABAC8 File Offset: 0x000A9CC8
		public string LastName { get; private set; }

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06002A77 RID: 10871 RVA: 0x000ABAD4 File Offset: 0x000A9CD4
		// (set) Token: 0x06002A78 RID: 10872 RVA: 0x000ABADC File Offset: 0x000A9CDC
		public string Email { get; private set; }

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06002A79 RID: 10873 RVA: 0x000ABAE8 File Offset: 0x000A9CE8
		// (set) Token: 0x06002A7A RID: 10874 RVA: 0x000ABAF0 File Offset: 0x000A9CF0
		public string Locale { get; private set; }

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06002A7B RID: 10875 RVA: 0x000ABAFC File Offset: 0x000A9CFC
		// (set) Token: 0x06002A7C RID: 10876 RVA: 0x000ABB04 File Offset: 0x000A9D04
		public bool IsAppUser { get; private set; }

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06002A7D RID: 10877 RVA: 0x000ABB10 File Offset: 0x000A9D10
		// (set) Token: 0x06002A7E RID: 10878 RVA: 0x000ABB18 File Offset: 0x000A9D18
		public string GameCenterId { get; private set; }

		// Token: 0x06002A7F RID: 10879 RVA: 0x000ABB24 File Offset: 0x000A9D24
		public void Update(object data)
		{
			this.UserId = new Id(Dot.Find("uid", data));
			this.FirstName = Dot.String("first_name", data, this.FirstName);
			this.LastName = Dot.String("last_name", data, this.LastName);
			this.IsAppUser = Dot.Bool("is_app_user", data, this.IsAppUser);
			this.Email = Dot.String("email", data, string.Empty);
			this.Locale = Dot.String("locale", data, string.Empty);
		}

		// Token: 0x06002A80 RID: 10880 RVA: 0x000ABBB8 File Offset: 0x000A9DB8
		public string GetImageUrl(FacebookUser.ImageType type)
		{
			return "https://graph.facebook.com/" + this.FacebookId + "/picture?return_ssl_resources=1&type=" + type.ToString();
		}

		// Token: 0x06002A81 RID: 10881 RVA: 0x000ABBE8 File Offset: 0x000A9DE8
		public static string GetImageUrlForUser(string fbId, FacebookUser.ImageType type)
		{
			return "https://graph.facebook.com/" + fbId + "/picture?return_ssl_resources=1&type=" + type.ToString();
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x000ABC08 File Offset: 0x000A9E08
		public static string GetImageUrlForUser(string fbId, int width, int height)
		{
			return string.Concat(new string[]
			{
				"https://graph.facebook.com/",
				fbId,
				"/picture?return_ssl_resources=1&width=",
				width.ToString(),
				"&height=",
				height.ToString()
			});
		}

		// Token: 0x020005F9 RID: 1529
		public enum ImageType
		{
			// Token: 0x040019C7 RID: 6599
			square,
			// Token: 0x040019C8 RID: 6600
			small,
			// Token: 0x040019C9 RID: 6601
			normal,
			// Token: 0x040019CA RID: 6602
			large
		}
	}
}
