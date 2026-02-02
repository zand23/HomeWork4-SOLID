// See https://aka.ms/new-console-template for more information
using System.Drawing;
using HomeWorke4.Task3;
using static HomeWorke4.Task3.Task3;
using static HomeWorke4.Task4.Task4;



			HomeWorke4.Task3.Task3.Rectangle rect = new Square();
			rect.Width = 5;
			rect.Height = 10;

			Console.WriteLine(rect.Area()); // انتظار: 50


			Shape shape = new Square { Side = 5 };
			Console.WriteLine(shape.Area()); // درست و بدون مشکل


			Bird bird = new Penguin();
			bird.Fly(); //  Exception


