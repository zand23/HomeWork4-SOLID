using System;
using System.Collections.Generic;
using System.Text;
using static HomeWorke4.Task3.Task3;

namespace HomeWorke4.Task3
{
    internal class Task3
    {
		//نقض شده
		public class Rectangle
		{
			public virtual int Width { get; set; }
			public virtual int Height { get; set; }

			public int Area()
			{
				return Width * Height;
			}
		}


		public class Square : Rectangle
		{
			public override int Width
			{
				set
				{
					base.Width = value;
					base.Height = value;
				}
			}

			public override int Height
			{
				set
				{
					base.Height = value;
					base.Width = value;
				}
			}

            public int Side { get; internal set; }
        }




	}
		//اصلاح شده
		abstract class Shape
		{
			public abstract int Area();

			public static implicit operator Shape(Square v)
			{
				throw new NotImplementedException();
			}
		}

		class Rectangle : Shape
		{
			public int Width { get; set; }
			public int Height { get; set; }

			public override int Area()
			{
				return Width * Height;
			}
		}




}
