using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005CE RID: 1486
	public class UserManager : Manager
	{
		// Token: 0x060028E7 RID: 10471 RVA: 0x000A6B34 File Offset: 0x000A4D34
		public override void Initialize(Config config)
		{
		}

		// Token: 0x170006A4 RID: 1700
		public User this[Id id]
		{
			get
			{
				User result;
				this._users.TryGetValue(id, out result);
				return result;
			}
		}

		// Token: 0x060028E9 RID: 10473 RVA: 0x000A6B58 File Offset: 0x000A4D58
		public User GetUser(Hashtable data)
		{
			Id id = new Id(Dot.Find("uid", data));
			if (id.Valid)
			{
				User user;
				if (!this._users.TryGetValue(id, out user))
				{
					Debug.Log("Created user : " + id + " {0}", new object[]
					{
						data
					});
					user = new User(id);
					this._users[user.Id] = user;
				}
				user.Update(data);
				return user;
			}
			return null;
		}

		// Token: 0x060028EA RID: 10474 RVA: 0x000A6BD8 File Offset: 0x000A4DD8
		public override void Async(string message, object payload)
		{
			if (message != null)
			{
				if (UserManager.<>f__switch$map2C == null)
				{
					UserManager.<>f__switch$map2C = new Dictionary<string, int>(1)
					{
						{
							"update",
							0
						}
					};
				}
				int num;
				if (UserManager.<>f__switch$map2C.TryGetValue(message, out num))
				{
					if (num == 0)
					{
						Debug.Log("UserManager got update {0}", new object[]
						{
							payload
						});
						this.GetUser(payload as Hashtable);
					}
				}
			}
		}

		// Token: 0x04001912 RID: 6418
		private Dictionary<Id, User> _users = new Dictionary<Id, User>();
	}
}
