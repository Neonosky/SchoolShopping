using System;
using System.Diagnostics.Metrics;
using System.IO;

namespace ShoppingList
{
	public class SaveNLoad
	{
		public static void Save()
		{
			string path = "zakupy.txt";

			using (StreamWriter Writer = new StreamWriter(path))
			{
				Writer.WriteLine("[Products]");
				foreach(Shopping _shopping in Program.ShoppingList)
				{
					Writer.WriteLine($"{_shopping.ProductName}|{_shopping.ProductPrice}");
				}

				Console.WriteLine($"Dane zostały zapisane do pliku: {path}");
			}
		}
	}
}

