using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWorke4.Task4
{
    internal class Task4
    {

		//نقض شده 
		public interface IMachine
		{
			void Print();
			void Scan();
			void Fax();
		}

		public class SimplePrinter : IMachine
		{
			public void Print()
			{
				Console.WriteLine("Printing...");
			}

			public void Scan()
			{
				throw new NotImplementedException();
			}

			public void Fax()
			{
				throw new NotImplementedException();
			}
		}
		//اصلاح شده 
			public interface IPrinter
			{
				void Print();
			}

			public interface IScanner
			{
				void Scan();
			}

			public interface IFax
			{
				void Fax();
			}

			public class SimplePrinter2 : IPrinter
			{
				public void Print()
				{
					Console.WriteLine("Printing...");
				}
			}

		public class MultiFunctionPrinter : IPrinter, IScanner, IFax
		{
			public void Print()
			{
				Console.WriteLine("Printing...");
			}

			public void Scan()
			{
				Console.WriteLine("Scanning...");
			}

			public void Fax()
			{
				Console.WriteLine("Faxing...");
			}
		}




	}
}
