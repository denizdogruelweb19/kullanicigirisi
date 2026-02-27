Console.WriteLine("kullanici adi giriniz: ");
string kullaniciadi=Console.ReadLine();
Console.WriteLine("Şifre Giriniz: ");
string sifre=Console.ReadLine();
if(kullaniciadi=="deniz" && sifre == "1234")
{
    Console.WriteLine("giriş başarılı");
}
else
{
    Console.WriteLine("giriş hatalı");
}
Console.ReadKey();
