using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.IO;

interface IAyarlanabilir
{
    void Ayarla(float val);
}

interface IBildirimServisi
{

}

interface ISenaryo
{
    void senaryoyuGerceklestir(List<Cihaz> cihazlar);
}

class CikisSenaryosu : ISenaryo
{
    public void senaryoyuGerceklestir(List<Cihaz> cihazlar)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz is IAyarlanabilir )
            {
                //Lamba ve Klima Iayarlanabilirdi
                if(cihaz.AcikMi)
                        cihaz.Kapat();
            }
            else
            {
                if (!cihaz.AcikMi)
                    cihaz.Ac();
            }
        }

        Console.WriteLine("Çıkış senaryosu çalıştırılıyor...");

        Console.WriteLine("Açık durumda bulunan Klime ve Lambalar kapatıldı");
        Console.WriteLine("Güvenlik sistemi açık duruma getirildi");
        Console.WriteLine();

    }
}

class GeceSenaryosu : ISenaryo
{
    public void senaryoyuGerceklestir(List<Cihaz> cihazlar)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz is IAyarlanabilir)
            {
                //Lamba ve Klima Iayarlanabilirdi
                if (cihaz.AcikMi)
                    cihaz.Kapat();
            }
            else
            {
                if (!cihaz.AcikMi)
                    cihaz.Ac();
            }
        }

        Console.WriteLine("Gece senaryosu çalıştırılıyor...");
        Console.WriteLine("Açık durumda bulunan Klime ve Lambalar kapatıldı");
        Console.WriteLine("Güvenlik sistemi açık duruma getirildi");
        Console.WriteLine();

    }
}

class KonsolBildirimServisi : IBildirimServisi
{

}

class CihazYonetici
{
    IBildirimServisi bildirimServisi;

    public CihazYonetici(IBildirimServisi bs)
    {
        bildirimServisi = bs;
    }

    private Cihaz CihazOlustur(string tur, string kimlik, string ad)
    {
        if (tur == "1")
        {
            //Lamba
            return new Lamba(kimlik, ad);
        }
        else if (tur == "2")
        {
            return new Klima(kimlik, ad);
        }
        else
        {
            return new GuvenlikSistemi(kimlik, ad);
        }


    }
    private Cihaz? CihazBul(List<Cihaz> cihazlar, string kimlik)
    {
        Cihaz aranancihaz = null;
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
            {
                aranancihaz = c;
                break;
            }

        }
        return aranancihaz;
    }
    public void CihazEkle(List<Cihaz> cihazlar)
    {
        string kimlik;
        bool aynıVar = false;
        string ad;
        string stur = null;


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
        {
            Console.WriteLine("Aynı kimlikte cihaz zaten bulunmaktadır");
            return;
        }


        Console.WriteLine("Ad: ");
        ad = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(stur))
        {
            Console.WriteLine("Cihaz Turu:");
            Console.WriteLine("1-) Lamba");
            Console.WriteLine("2-) Klima");
            Console.WriteLine("3-) Güvenlik Sistemi");
            stur = Console.ReadLine();
            if (stur == "1" || stur == "2" || stur == "3")
            {

                break;
            }
            else
            {
                stur = "";
                Console.WriteLine("Geçerli bir tür giriniz!");
                Console.WriteLine();
            }
        }

        Cihaz yeniCihaz = CihazOlustur(stur, kimlik, ad);
        cihazlar.Add(yeniCihaz);
        Console.WriteLine();
        Console.WriteLine($"{yeniCihaz.Ad} isimli cihaz basariyla olusturuldu.");
        Console.WriteLine();
    }
    public string? CihazAcKapa(List<Cihaz> cihazlar)
    {
        string kimlik;
        Console.WriteLine("Lütfen durumunu degistermek istediginiz cihazın kimligini giriniz: ");
        kimlik = Console.ReadLine();
        Console.WriteLine();
        Cihaz arananCihaz = CihazBul(cihazlar, kimlik);

        if (arananCihaz != null)
        {
            string mesaj; 
            if (arananCihaz.AcikMi)
            {
                mesaj = arananCihaz.Kapat();
                Console.WriteLine("Cihaz kapatıldı.");
                Console.WriteLine();
                return mesaj;
            }
            else
            {
                mesaj = arananCihaz.Ac();
                Console.WriteLine("Cihaz acildi");
                Console.WriteLine();
                return mesaj;
            }
        }
        else
        {
            Console.WriteLine("Aranan kimlikte cihaz bulunamadı!");
            Console.WriteLine();
            return null;
        }
    }
    public void CihazlarıListele(List<Cihaz> cihazlar)
    {
        int sıra = 0;
        Console.WriteLine();
        Console.WriteLine("---------------");
        foreach (Cihaz c in cihazlar)
        {
            Console.WriteLine();
            sıra++;
            Console.WriteLine("Cihaz " + sıra + "->");
            c.BilgileriGöster();
            Console.WriteLine("---------------");
        }
        if (sıra == 0)
        {
            Console.WriteLine("Herhangi bir cihaz ekli degil!!");

        }
        Console.WriteLine();
    }
    public string? CihazAyarla(List<Cihaz> cihazlar)
    {

        Console.WriteLine("----------");
        Console.WriteLine("Cihazın kimlik degerini giriniz:");
        string kimlik = Console.ReadLine();
        Cihaz aranancihaz = CihazBul(cihazlar, kimlik);

        if (aranancihaz != null)
        {
            if (aranancihaz is IAyarlanabilir)
            {
                var Icihaz = aranancihaz as IAyarlanabilir;
                Console.WriteLine("Ayarlamak istediginiz degeri giriniz:");
                if (float.TryParse(Console.ReadLine(), out float value))
                {
                    Icihaz.Ayarla(value);
                    if (aranancihaz.AcikMi)
                        return $"{aranancihaz.Ad} cihazı {value} değerine ayarlandı";
                }
                else
                {
                    Console.WriteLine("Geçerli bir sayı giriniz.");
                }
            }
            else
            {
                Console.WriteLine("Kimligi girilen cihaz ayarlanabilir cihaz degil.");
                Console.WriteLine();
            }
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Girilen kimlikte cihaz bulunamadı!");
        }
        return null;
    }
    public string? SenaryoyaGec(List<Cihaz> cihazlar)
    {
        Console.WriteLine();

        Console.WriteLine("Geçmek istediğiniz senaryo durumunu seçiniz: ");
        Console.WriteLine("1-) Gece Senaryosu");
        Console.WriteLine("2-) Cıkıs Senaryosu");
        Console.WriteLine();
        Console.Write("--> ");

        string secim  = Console.ReadLine();
        while (secim != "1" && secim != "2")
        {
            Console.WriteLine("Geçerli bir seçim giriniz.");
            Console.WriteLine("1-) Gece Senaryosu");
            Console.WriteLine("2-) Cıkıs Senaryosu");
            Console.WriteLine();
            Console.Write("--> ");
            secim = Console.ReadLine();
        }

        ISenaryo senaryo;

        if (secim == "1")
        {
            //Gece
            senaryo = new GeceSenaryosu();
            senaryo.senaryoyuGerceklestir(cihazlar);
            return "Gece senaryosuna gecildi";

        }
        else if (secim== "2")
        {
            //Çıkıs
            senaryo = new CikisSenaryosu();
            senaryo.senaryoyuGerceklestir(cihazlar);
            return "Çıkış senaryosuna gecildi";

        }
        else
        {
            return null;
        }

    }


}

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

    public string Ac()
    {
        AcikMi = true;
        return $"{Ad} açıldı";
    }
    public string Kapat()
    {
        AcikMi = false;
        return $"{Ad} kapatıldı";
    }
    public virtual void BilgileriGöster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.Write($"Durum: ");
        Console.WriteLine(AcikMi ? "Acik" : "Kapali");
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    public Lamba(string kimlik, string ad) : base(kimlik, ad) { }
    private float parlaklık = 50;

    public void Ayarla(float val)
    {
        if (AcikMi)
        {
            if (val < 0 || val > 100)
            {
                throw new ArgumentException("Gecerli degler degil.");

            }
            else
            {
                parlaklık = val;
            }
        }
        else
        {
            Console.WriteLine("Cihaz acik degil!");
            Console.WriteLine("Kapali cihaz ayarlanamaz");
            Console.WriteLine();
        }
    }

    public override void BilgileriGöster()
    {
        base.BilgileriGöster();
        Console.WriteLine("Tur: Lamba");
        Console.WriteLine($"Parlaklık: %{parlaklık}");
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public Klima(string kimlik, string ad) : base(kimlik, ad) { }
    private float hedefsicaklik = 24;

    public void Ayarla(float val)
    {
        if (AcikMi)
        {
            if (val < 16 || val > 30)
            {
                throw new ArgumentException("Gecerli degler degil.");

            }
            else
            {
                hedefsicaklik = val;
            }
        }
        else
        {
            Console.WriteLine("Cihaz acik degil!");
            Console.WriteLine("Kapali cihaz ayarlanamaz");
            Console.WriteLine();
        }
    }
    public override void BilgileriGöster()
    {
        base.BilgileriGöster();
        Console.WriteLine("Tur: Klima");
        Console.WriteLine($"Hedef Sicaklik: {hedefsicaklik}C");

    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad) { }
    public override void BilgileriGöster()
    {
        base.BilgileriGöster();
        Console.WriteLine("Tur: Guvenlik Sistemi");
    }
}


class DosyaKayitServisi
{
    string kayıtDosyası = "islem_gecmisi.txt";

    public void DosyaKayıt(string bilgi)
    {
        File.AppendAllText(kayıtDosyası, bilgi + Environment.NewLine);
    }

    public List<string> GecmisOku() 
    {
        if (!File.Exists(kayıtDosyası))
        {
            return new List<string>();
        }
        return new List<string>(File.ReadAllLines(kayıtDosyası));
    }

}


class Program
{
    public static void Main()
    {
        int choice = -1;
        List<Cihaz> cihazlar = new List<Cihaz>();
        IBildirimServisi konsolBildirimServisi = new KonsolBildirimServisi();
        CihazYonetici cihazYonetici = new CihazYonetici(konsolBildirimServisi);
        DosyaKayitServisi kayıtServisi = new DosyaKayitServisi();
       
        while (choice != 0)
        {
            try
            {
                while (choice != 0)
                {
                    MenuInfo();
                    string log = null;

                    Console.WriteLine("Seciminizi giriniz: ");
                    string userInput = Console.ReadLine();
                    bool gecerliSayı = int.TryParse(userInput, out choice);
                    if (!gecerliSayı)
                    {
                        Console.WriteLine("Gecerli bir sayı değil.");
                        choice = -1;
                        continue;
                    }

                    switch (choice)
                    {
                        case 1:
                            //ekleme
                            cihazYonetici.CihazEkle(cihazlar);
                            break;
                        case 2:
                            //Cihaz Aç/Kapat 
                            log = cihazYonetici.CihazAcKapa(cihazlar);
                            break;
                        case 3:
                            //Cihaz listeleme
                            cihazYonetici.CihazlarıListele(cihazlar);
                            break;
                        case 4:
                            //Cihaz ayarlama
                            log = cihazYonetici.CihazAyarla(cihazlar);
                            break;

                        case 5:
                            //Senaryo Ayarlama
                            log = cihazYonetici.SenaryoyaGec(cihazlar);
                            break;

                        case 6:
                            //İşlem geçmişi
                            Console.WriteLine();
                            List<string> kayıtlar = kayıtServisi.GecmisOku();
                            if (kayıtlar.Count == 0)
                            {
                                Console.WriteLine("Henüz herhangi bir kayıt girilmemiş.");
                             
                            }
                            else
                            {
                                Console.WriteLine("Kayıt geçmişi:");
                                foreach(string satır in kayıtlar)
                                {
                                    Console.WriteLine(satır);
                                }

                            }
                            Console.WriteLine();
                            break;

                        case 0:
                            Console.WriteLine("**********");
                            Console.WriteLine("Byee");
                            kayıtServisi.DosyaKayıt("Program kapatıldı.");
                            break;

                        default:
                            Console.WriteLine("Gecerli bir sayı giriniz.");
                            choice = -1;
                            break;
                    }

                    if(log!= null)
                        kayıtServisi.DosyaKayıt(log);

                }

            }
            catch (Exception e)
            {
                Console.WriteLine("Expection alındı: ",e.Message);
            }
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
        Console.WriteLine("5-) Senaryo Calistir");
        Console.WriteLine("6-) Islem Gecmisi Göster");

        Console.WriteLine();
        Console.WriteLine("0-) Bitir");

    }

}
