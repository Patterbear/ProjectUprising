using System;

namespace EB
{
	// Token: 0x0200038C RID: 908
	public static class SignedRequest
	{
		// Token: 0x06001678 RID: 5752 RVA: 0x0005E55C File Offset: 0x0005C75C
		public static byte[] Parse(string contents, Hmac hmac)
		{
			string[] array = contents.Split(new char[]
			{
				'.'
			});
			if (array.Length != 2)
			{
				return null;
			}
			string b = array[0];
			string text = array[1];
			hmac.Update(Encoding.GetBytes(text));
			string a = Encoding.ToBase64Url(hmac.Final());
			if (a != b)
			{
				return null;
			}
			return Encoding.BytesFromBase64Url(text);
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x0005E5BC File Offset: 0x0005C7BC
		public static string Stringify(byte[] payload, Hmac hmac)
		{
			string text = Encoding.ToBase64Url(payload);
			hmac.Update(Encoding.GetBytes(text));
			byte[] data = hmac.Final();
			return Encoding.ToBase64Url(data) + "." + text;
		}
	}
}
