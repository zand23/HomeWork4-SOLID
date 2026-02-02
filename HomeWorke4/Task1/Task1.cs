using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWorke4.Task1
{
	// به این نکته اشاره دارد که توابع و کلاس های مختلف، هر کدام فقط مسئول یک قسمت منطقی از سیستم هستند.
	// یعنی هر کدام از کلاس ها یا توابع برنامه فقط و فقط باید یک کار یا وظیفه را انجام دهند
	// کلاس مدل کاربر
	public class User
	{
		public int Id { get; set; }
		public string Name { get; set; }
	}
	//نقص شده 
	public class UserManager
	{

		public User GetUser(int id)
		{

			Console.WriteLine($"Fetching user {id} from database...");
			return new User { Id = id, Name = "Ali" };
		}

		public void SendWelcomeEmail(User user)
		{
			Console.WriteLine($"Sending welcome email to {user.Name}...");
		}
	}

	//اصلاح شده 
		public class UserRepository
		{
			public User GetUser(int id)
			{
				Console.WriteLine($"Fetching user {id} from database...");
				return new User { Id = id, Name = "Ali" };
			}
		}


		public class EmailService
		{
			public void SendWelcomeEmail(User user)
			{
				Console.WriteLine($"Sending welcome email to {user.Name}...");
			}
		}
}