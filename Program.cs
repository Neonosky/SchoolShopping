namespace ShoppingList;
using System;
using System.Diagnostics;

class Program
{
    public static List<Shopping> ShoppingList = new List<Shopping>();

    static void Main(string[] args)
    {
        start:
            int choice = UserInput.AsInt32("1.Wyświetl listę zakupów\n2.Dodaj nowy produkt\n3.Usuń produkt\n4.Zapisz i zakończ");

            switch (choice)
            {
                default:
                    goto start;

            case 1:
                PrintProducts(ShoppingList);
                goto start;

            case 2:
                Shopping Product = new Shopping();
                Product.ProductName = UserInput.AsString("Podaj nazwę produktu: ");
                goto start;
            case 3:
                if (ShoppingList.Count != 0)
                {
                    PrintProducts(ShoppingList);
                    int RemoveIndex = UserInput.AsInt32("Podaj index do usunięcia");
                    try
                    {
                        ShoppingList.RemoveAt(RemoveIndex - 1);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Coś poszło nie tak");
                    }
                }
                else
                {
                    Console.WriteLine("Nie ma co usunąć");
                }
                goto start;


            }
    }
    static void PrintProducts(List<Shopping> _ShoppingList)
    {
        if(_ShoppingList.Count != 0)
        {
            Console.WriteLine("Products: ");
            int i = 1;
            foreach (Shopping _shopping in _ShoppingList)
            {
                Console.WriteLine(i + ".\n      nazwa produktu: "+ _shopping.ProductName+ "\n      cena produktu: "+_shopping.ProductPrice+ "\n      kategoria produktu: "+_shopping.ProductCategory);
            }
        }
    }
}
