using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWorke4.Task2
{
    internal class Task2
    {

			//نقص شده 
			public double CalculateDiscount(string customerType, double amount)
			{
				if (customerType == "Regular")
					return amount * 0.1;
				else if (customerType == "VIP")
					return amount * 0.2;
				else
					return 0;
			}	



		//اصلاح شده 
		public interface IDiscountStrategy
		{
			double CalculateDiscount(double amount);
		}

		public class RegularDiscount : IDiscountStrategy
		{
			public double CalculateDiscount(double amount)
			{
				return amount * 0.1;
			}
		}

		public class VipDiscount : IDiscountStrategy
		{
			public double CalculateDiscount(double amount)
			{
				return amount * 0.2;
			}
		}


		public class DiscountCalculator
		{
			public double Calculate(IDiscountStrategy discountStrategy, double amount)
			{
				return discountStrategy.CalculateDiscount(amount);
			}
		}
	}

}
