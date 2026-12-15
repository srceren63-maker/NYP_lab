using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AkilliEvYonetimi.Final
{
    public enum CihazTuru
    {
        Lamba,
        Klima,
        GuvenlikSistemi
    }

    public interface IAyarlanabilir
    {
        void AyarYap(int deger);
        string AyarBilgisi();
    }

    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    public class DosyaKayitServisi
    {
        private readonly string _dosyaYolu;

        public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.log")
        {
            _dosyaYolu = dosyaYolu;
        }

        public void KayitEkle(string islemDetayi)
        {
            string satir = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {islemDetayi}{Environment.NewLine}";
            File.AppendAllText(_dosyaYolu, satir);
        }

        public IReadOnlyList<string> GecmisOku()
        {
            if (!File.Exists(_dosyaYolu))
            {
                return Array.Empty<string>();
            }

            return File.ReadAllLines(_dosyaYolu);
        }
    }

    public abstract class Cihaz
    {
        public int Kimlik { get; protected set; }
        public string Ad { get; protected set; }
        public CihazTuru Tur { get; protected set; }
        public bool AcikMi { get; protected set; }

        protected Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false;
        }

        public virtual void Ac()
        {
            AcikMi = true;
        }

        public virtual void Kapat()
        {
            AcikMi = false;
        }

        public virtual string BilgiAl()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            string ekBilgi = this is IAyarlanabilir ayarlanabilir ? $" | {ayarlanabilir.AyarBilgisi()}" : "";
            return $"[ID: {Kimlik}] Ad: {Ad} | Tür: {Tur} | Durum: {durum}{ekBilgi}";
        }
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        private int _parlaklik;

        public int Parlaklik
        {
            get => _parlaklik;
            private set
            {
                if (value < 1 || value > 100)
                {
                    throw new ArgumentOutOfRangeException(nameof(Parlaklik), "Parlaklık değeri 1 ile 100 arasında olmalıdır.");
                }
                _parlaklik = value;
            }
        }

        public Lamba(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Lamba)
        {
            _parlaklik = 50;
        }

        public void AyarYap(int deger)
        {
            Parlaklik = deger;
        }

        public string AyarBilgisi()
        {
            return $"Parlaklık: %{Parlaklik}";
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        private int _hedefSicaklik;

        public int HedefSicaklik
        {
            get => _hedefSicaklik;
            private set
            {
                if (value < 16 || value > 30)
                {
                    throw new ArgumentOutOfRangeException(nameof(HedefSicaklik), "Hedef sıcaklık 16 ile 30 °C arasında olmalıdır.");
                }
                _hedefSicaklik = value;
            }
        }

        public Klima(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Klima)
        {
            _hedefSicaklik = 24;
        }

        public void AyarYap(int deger)
        {
            HedefSicaklik = deger;
        }

        public string AyarBilgisi()
        {
            return $"Hedef Sıcaklık: {HedefSicaklik} °C";
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
        {
        }
    }

    public class IslemSonucu
    {
        public bool Basarili { get; }
        public string Mesaj { get; }

        private IslemSonucu(bool basarili, string mesaj)
        {
            Basarili = basarili;
            Mesaj = mesaj;
        }

        public static IslemSonucu Basari() => new IslemSonucu(true, string.Empty);
        public static IslemSonucu Hata(string mesaj) => new IslemSonucu(false, mesaj);
    }

    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar = new List<Cihaz>();
        private readonly IBildirimServisi _bildirimServisi;
        private readonly DosyaKayitServisi _dosyaKayitServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi dosyaKayitServisi)
        {
            _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
            _dosyaKayitServisi = dosyaKayitServisi ?? throw new ArgumentNullException(nameof(dosyaKayitServisi));
        }

        public IslemSonucu CihazEkle(int kimlik, string ad, CihazTuru tur, bool kayitTut = true)
        {
            if (CihazBul(kimlik) != null)
            {
                return IslemSonucu.Hata($"{kimlik} kimliğine sahip bir cihaz zaten mevcut!");
            }

            if (string.IsNullOrWhiteSpace(ad))
            {
                return IslemSonucu.Hata("Cihaz adı boş olamaz.");
            }

            if (!Enum.IsDefined(typeof(CihazTuru), tur))
            {
                return IslemSonucu.Hata("Geçersiz cihaz türü.");
            }

            ad = ad.Trim();

            Cihaz yeniCihaz = tur switch
            {
                CihazTuru.Lamba => new Lamba(kimlik, ad),
                CihazTuru.Klima => new Klima(kimlik, ad),
                CihazTuru.GuvenlikSistemi => new GuvenlikSistemi(kimlik, ad),
                _ => null
            };

            if (yeniCihaz == null)
            {
                return IslemSonucu.Hata("Geçersiz cihaz türü.");
            }

            _cihazlar.Add(yeniCihaz);
            string mesaj = $"{yeniCihaz.Ad} ({yeniCihaz.Tur}) sisteme eklendi.";
            _bildirimServisi.BildirimGonder(mesaj);
            if (kayitTut)
            {
                _dosyaKayitServisi.KayitEkle(mesaj);
            }
            return IslemSonucu.Basari();
        }

        public Cihaz CihazBul(int kimlik)
        {
            return _cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
        }

        public IReadOnlyList<Cihaz> CihazlariListele()
        {
            return _cihazlar.AsReadOnly();
        }

        public IslemSonucu CihazAc(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                return CihazBulunamadi(kimlik);
            }

            cihaz.Ac();
            string mesaj = $"{cihaz.Ad} açıldı.";
            _bildirimServisi.BildirimGonder(mesaj);
            _dosyaKayitServisi.KayitEkle(mesaj);
            return IslemSonucu.Basari();
        }

        public IslemSonucu CihazKapat(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                return CihazBulunamadi(kimlik);
            }

            cihaz.Kapat();
            string mesaj = $"{cihaz.Ad} kapatıldı.";
            _bildirimServisi.BildirimGonder(mesaj);
            _dosyaKayitServisi.KayitEkle(mesaj);
            return IslemSonucu.Basari();
        }

        public IslemSonucu CihazAyarla(int kimlik, int deger)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                return CihazBulunamadi(kimlik);
            }

            if (!cihaz.AcikMi)
            {
                return IslemSonucu.Hata($"'{cihaz.Ad}' kapalı durumda. Ayar yapmadan önce cihazı açınız.");
            }

            if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
            {
                return IslemSonucu.Hata($"'{cihaz.Ad}' ({cihaz.Tur}) ayarlanabilir bir cihaz değildir.");
            }

            try
            {
                ayarlanabilirCihaz.AyarYap(deger);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return IslemSonucu.Hata(ex.Message);
            }

            string mesaj = $"{cihaz.Ad} ayarlandı. ({ayarlanabilirCihaz.AyarBilgisi()})";
            _bildirimServisi.BildirimGonder(mesaj);
            _dosyaKayitServisi.KayitEkle(mesaj);
            return IslemSonucu.Basari();
        }

        public IslemSonucu SenaryoCalistir(int senaryoSecim)
        {
            if (senaryoSecim != 1)
            {
                return IslemSonucu.Hata("Geçersiz senaryo seçimi.");
            }

            foreach (Cihaz cihaz in _cihazlar)
            {
                if (cihaz.Tur == CihazTuru.Lamba || cihaz.Tur == CihazTuru.Klima)
                {
                    cihaz.Kapat();
                }
                else if (cihaz.Tur == CihazTuru.GuvenlikSistemi)
                {
                    cihaz.Ac();
                }
            }

            string mesaj = "'Evden Çıkış' senaryosu çalıştırıldı: Lambalar ve klimalar kapatıldı, güvenlik sistemi açıldı.";
            _bildirimServisi.BildirimGonder(mesaj);
            _dosyaKayitServisi.KayitEkle(mesaj);
            return IslemSonucu.Basari();
        }

        public IReadOnlyList<string> IslemGecmisiniGetir()
        {
            return _dosyaKayitServisi.GecmisOku();
        }

        private static IslemSonucu CihazBulunamadi(int kimlik)
        {
            return IslemSonucu.Hata($"{kimlik} kimliğine sahip bir cihaz bulunamadı.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            DosyaKayitServisi dosyaKayitServisi = new DosyaKayitServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, dosyaKayitServisi);

            yonetici.CihazEkle(1, "Salon Avizesi", CihazTuru.Lamba, kayitTut: false);
            yonetici.CihazEkle(2, "Yatak Odası Kliması", CihazTuru.Klima, kayitTut: false);
            yonetici.CihazEkle(3, "Giriş Kamerası", CihazTuru.GuvenlikSistemi, kayitTut: false);

            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV CİHAZ YÖNETİMİ ---");
                Console.WriteLine("1 - Cihazlari Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Ac");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("6 - Senaryo Calistir");
                Console.WriteLine("7 - Islem Gecmisini Goster");
                Console.WriteLine("0 - Cikis");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        IReadOnlyList<Cihaz> cihazlar = yonetici.CihazlariListele();
                        if (cihazlar.Count == 0)
                        {
                            Console.WriteLine("Sistemde kayıtlı cihaz bulunmuyor.");
                        }
                        else
                        {
                            foreach (Cihaz cihaz in cihazlar)
                            {
                                Console.WriteLine(cihaz.BilgiAl());
                            }
                        }
                        break;

                    case "2":
                        if (!SayiOku("Cihaz Kimliği (ID): ", "Geçerli bir sayısal kimlik giriniz.", out int yeniId))
                        {
                            break;
                        }

                        Console.Write("Cihaz Adı: ");
                        string ad = Console.ReadLine();

                        if (!SayiOku("Cihaz Türü seçiniz (0: Lamba, 1: Klima, 2: GuvenlikSistemi): ", "Geçersiz cihaz türü.", out int turSecim))
                        {
                            break;
                        }

                        HataVarsaYaz(yonetici.CihazEkle(yeniId, ad, (CihazTuru)turSecim));
                        break;

                    case "3":
                        if (SayiOku("Açmak istediğiniz cihazın Kimliği (ID): ", "Geçerli bir sayısal kimlik giriniz.", out int acId))
                        {
                            HataVarsaYaz(yonetici.CihazAc(acId));
                        }
                        break;

                    case "4":
                        if (SayiOku("Kapatmak istediğiniz cihazın Kimliği (ID): ", "Geçerli bir sayısal kimlik giriniz.", out int kapatId))
                        {
                            HataVarsaYaz(yonetici.CihazKapat(kapatId));
                        }
                        break;

                    case "5":
                        if (!SayiOku("Ayar yapmak istediğiniz cihazın Kimliği (ID): ", "Geçerli bir sayısal kimlik giriniz.", out int ayarId))
                        {
                            break;
                        }

                        if (!SayiOku("Yeni değeri giriniz (Lamba: parlaklık 1-100 | Klima: sıcaklık 16-30 °C): ", "Geçerli bir sayısal değer giriniz.", out int yeniDeger))
                        {
                            break;
                        }

                        HataVarsaYaz(yonetici.CihazAyarla(ayarId, yeniDeger));
                        break;

                    case "6":
                        Console.WriteLine("1 - Evden Çıkış");
                        if (SayiOku("Senaryo seçiniz: ", "Geçersiz senaryo seçimi.", out int senaryoSecim))
                        {
                            HataVarsaYaz(yonetici.SenaryoCalistir(senaryoSecim));
                        }
                        break;

                    case "7":
                        IReadOnlyList<string> gecmis = yonetici.IslemGecmisiniGetir();
                        if (gecmis.Count == 0)
                        {
                            Console.WriteLine("Henüz kayıt bulunmamaktadır.");
                        }
                        else
                        {
                            foreach (string satir in gecmis)
                            {
                                Console.WriteLine(satir);
                            }
                        }
                        break;

                    case "0":
                        Console.WriteLine("Çıkış yapılıyor...");
                        return;

                    default:
                        Console.WriteLine("Hata: Geçersiz menü seçimi.");
                        break;
                }
            }
        }

        static bool SayiOku(string istem, string hataMesaji, out int deger)
        {
            Console.Write(istem);
            if (int.TryParse(Console.ReadLine(), out deger))
            {
                return true;
            }

            Console.WriteLine($"Hata: {hataMesaji}");
            return false;
        }

        static void HataVarsaYaz(IslemSonucu sonuc)
        {
            if (!sonuc.Basarili)
            {
                Console.WriteLine($"Hata: {sonuc.Mesaj}");
            }
        }
    }
}