using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWorke4.Task5
{
    internal class Task5
    {

		//نقص شده
		public class ZarinPalPayment
		{
			public void Pay(decimal amount)
			{
				Console.WriteLine("پرداخت با زرین‌پال انجام شد");
			}
		}

		public class PaymentService
		{
			private ZarinPalPayment _payment = new ZarinPalPayment();

			public void ProcessPayment(decimal amount)
			{
				_payment.Pay(amount);
			}
		}

	}


	// اصلاح شده

	public interface IPaymentGateway
	{
		void Pay(decimal amount);
	}

	public class ZarinPalPayment : IPaymentGateway
	{
		public void Pay(decimal amount)
		{
			Console.WriteLine("successfully ZarinPalPayment");
		}
	}

	public class PayPalPayment : IPaymentGateway
	{
		public void Pay(decimal amount)
		{
			Console.WriteLine("successfully PayPalPayment");
		}
	}


	public class PaymentService
	{
		private readonly IPaymentGateway _paymentGateway;

		public PaymentService(IPaymentGateway paymentGateway)
		{
			_paymentGateway = paymentGateway;
		}

		public void ProcessPayment(decimal amount)
		{
			_paymentGateway.Pay(amount);
		}
	}

}
