using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Text;

namespace HomeWorke4.Task7
{
    internal class Task7
    {
		public class Product
		{
			public string Name { get; set; }
			public decimal Price { get; set; }
		}

		public interface IDiscountStrategy
		{ 
			decimal ApplyDiscount(decimal price);
		}
		//تخفیف درصدی
		public class PercentageDiscount : IDiscountStrategy
		{
			private readonly decimal _percent;

			public PercentageDiscount(decimal percent)
			{
				_percent = percent;
			}

			public decimal ApplyDiscount(decimal price)
			{
				return price - (price * _percent / 100);
			}
		}

		//تخفیف مبلغ ثابت
		public class FixedAmountDiscount : IDiscountStrategy
		{
			private readonly decimal _amount;

			public FixedAmountDiscount(decimal amount)
			{
				_amount = amount;
			}

			public decimal ApplyDiscount(decimal price)
			{
				return price - _amount;
			}
		}

		//abstraction برای ارسال ایمیل
		public interface IEmailService
		{
			void SendEmail(string email, string message);
		}
		public class EmailService : IEmailService
		{
			public void SendEmail(string email, string message)
			{
				// پیاده‌سازی واقعی نیاز نیست
				// فقط امضا متد مهمه
			}
		}

		//سرویس سفارش (ماژول سطح بالا)
		// اینجاست که DIP رعایت میشه
		public class OrderService
		{
			private readonly IDiscountStrategy _discountStrategy;
				private readonly IEmailService _emailService;

				public OrderService(
					IDiscountStrategy discountStrategy,
					IEmailService emailService)
				{
					_discountStrategy = discountStrategy;
					_emailService = emailService;
				}

				public decimal PlaceOrder(Product product, string customerEmail)
				{
					decimal finalPrice = _discountStrategy.ApplyDiscount(product.Price);

					_emailService.SendEmail(
						customerEmail,
						$"خرید شما با موفقیت انجام شد. مبلغ نهایی: {finalPrice}"
					);

					return finalPrice;
				}
			}


		}
		}
