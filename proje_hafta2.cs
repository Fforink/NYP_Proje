using System;
using System.Collections.Generic;

abstract class Cihaz
{
    public string Kimlik { get; private set; }
    public string Ad { get; private set; }
    public bool AcikMi { get; private set; } = false;

    public Cihaz(string kimlik, string ad)
    {
        if (string.IsNullOrEmpty(kimlik))
            throw new ArgumentException("Kimlik boş bırakılamaz!");

        if (string.IsNullOrEmpty(ad))
            throw new ArgumentException("Ad bos birakilamaz!");
        Kimlik = kimlik;
        Ad = ad;

    }

    public void Ac()
    {
        AcikMi = true;
    }
    public void Kapat()
    {
        AcikMi = false;
    }
    public void BilgileriGöster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.Write($"Durum:");
        Console.WriteLine(AcikMi ? "Acik" : "Kapali");
    }
}


interface IAyarlanabilir
{

}

class Lamba : Cihaz, IAyarlanabilir
{
    public Lamba(string kimlik ,string ad) : base(kimlik,ad) { }
    private float parlaklık = 50;
    public float Parlaklık
    {
        get;
        set 
        {
            if ( value < 0 || value>100)
            {
                throw new ArgumentException("Atama yapılamaz");
            }
            else
            {
                parlaklık =(value);
            }
        }
    }

}

class Klima : Cihaz ,IAyarlanabilir
{
    public Klima(string kimlik, string ad) : base(kimlik, ad) { }
    private float hedefsicaklik;
    public float Hedefsicaklik
    {
        get;
      
        set
        {
            if (value < 16 || value > 30)
            {
                throw new ArgumentException("Atama yapılamaz");
            }
            else
            {
                hedefsicaklik =value;
            }
        }
    }


}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad) { }
}


class Program
{
    public static void Main()
    {
        try
        {
            List<Cihaz> cihazlar = new List<Cihaz>();
            int choice = -1;
            while (choice != 0)
            {
                MenuInfo();

                Console.WriteLine("Seciminizi giriniz: ");
                string userInput = Console.ReadLine();
                bool gecerliSayı = int.TryParse(userInput, out choice);
                if (!gecerliSayı)
                {
                    Console.WriteLine("Gecerli bir sayı değil.");
                    choice = -1;
                    continue;
                }
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        //ekleme

                        string kimlik;
                        bool aynıVar = false;
                        string ad;
                        string stur;
                  

                        Console.WriteLine("Cihaz için gerekli bilgileri doldurunuz:");
                        Console.WriteLine();
                        Console.WriteLine("Kimlik: ");
                        kimlik = Console.ReadLine();
                        foreach (Cihaz c in cihazlar)
                        {
                            if (c.Kimlik == kimlik)
                            {
                                Console.WriteLine();
                                Console.WriteLine("Aynı kimlikte iki cihaz bulunamaz!!");
                                Console.WriteLine();

                                aynıVar = true;
                                break;
                            }
                        }
                        if (aynıVar)
                            break;
                        Console.WriteLine("Ad: ");
                        ad = Console.ReadLine();

                        Cihaz yeniCihaz = new Cihaz(kimlik, ad);
                        cihazlar.Add(yeniCihaz);
                        break;
                    case 2:
                        string k;
                        bool bulundu = false;
                        Console.WriteLine("Lütfen durumunu degistermek istediginiz cihazın kimligini giriniz: ");
                        k = Console.ReadLine();
                        Console.WriteLine();
                        foreach (Cihaz c in cihazlar)
                        {
                            if (c.Kimlik == k)
                            {
                                if (c.AcikMi)
                                {
                                    c.Kapat();
                                    Console.WriteLine("Cihaz kapatıldı.");
                                }
                                else
                                {
                                    c.Ac();
                                    Console.WriteLine("Cihaz acildi");

                                }
                                bulundu = true;
                                Console.WriteLine();
                                break;
                            }
                        }
                        if (!bulundu)
                            Console.WriteLine("Aranan kimlikte cihaz bulunamadı!");
                        Console.WriteLine();
                        break;

                    case 3:
                        int sıra = 0;
                        Console.WriteLine();
                        foreach (Cihaz c in cihazlar)
                        {
                            Console.WriteLine();
                            sıra++;
                            Console.WriteLine("Cihaz " + sıra + ":");
                            c.BilgileriGöster();
                            Console.WriteLine("**********");
                        }
                        if (sıra == 0)
                        {
                            Console.WriteLine("Herhangi bir cihaz ekli degil!!");
                            Console.WriteLine();
                        }
                        break;

                    case 4:
                        //Cihaz ayarlama
                        CihazAyarla(cihazlar);
                        break;



                    case 0:
                        Console.WriteLine("**********");
                        Console.WriteLine("Byee");
                        break;

                    default:
                        Console.WriteLine("Gecerli bir sayı giriniz.");
                        choice = -1;
                        break;


                }

            }

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    public static void MenuInfo()
    {
        Console.WriteLine("-----MENU-----");
        Console.WriteLine();
        Console.WriteLine("1-) Yeni cihaz ekle");
        Console.WriteLine("2-) Cihaz ac/kapat");
        Console.WriteLine("3-) Cihazlari listele");
        Console.WriteLine("4-) Cihaz ayarla");

        Console.WriteLine();
        Console.WriteLine("0-) Bitir");

    }

    public static void CihazAyarla(List<Cihaz> cihazlar)
    {
        bool bulundu = false;
        Cihaz icihaz = null;

        Console.WriteLine();
        Console.WriteLine("Cihaz kimligini giriniz: ");
        string k = Console.ReadLine();
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz.Kimlik == k)
            {
                bulundu = true;
                icihaz = cihaz;
                break;
            }
        }
        if (bulundu) 
        {
            if (icihaz.AcikMi == false)
            {
                Console.WriteLine("Kapali bir cihaz ayarlanamaz");
                Console.WriteLine();

            }
            else
            {
                if (icihaz is IAyarlanabilir)
                {
                    if (icihaz is Lamba)
                    {
                        Lamba cihaz = (Lamba)icihaz;
                        Console.WriteLine("Lamba icin ayarlamak istediginiz yeni yuzdeligi giriniz:");
                        string sparlaklık = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(sparlaklık))
                        {
                            Console.WriteLine("Ayarlanan deger bos birakilamaz!");
                            Console.WriteLine();
                        }
                        else
                        {
                            cihaz.Parlaklık = float.Parse(sparlaklık);
                        }

                    }
                    else if (icihaz is Klima)
                    {

                    }
                }
                else
                {
                    Console.WriteLine("Secilen cihaz ayarlanabilir bir cihaz degildir.");
                    Console.WriteLine();
                }
            }
        }
        else
        {
            Console.WriteLine("Girilen kimlikte cihaz bulunamadı.");
            Console.WriteLine();
        }
        return;
    }


}
