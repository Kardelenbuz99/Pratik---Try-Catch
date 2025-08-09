using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Bir sayı giriniz: ");
            int sayi = int.Parse(Console.ReadLine()); // Geçersiz girişte hata oluşur
            int kare = sayi * sayi;
            Console.WriteLine($"Girdiğiniz sayının karesi: {kare}");
        }
        catch
        {
            Console.WriteLine("Geçersiz giriş! Lütfen bir sayı giriniz.");
        }
    }
}
