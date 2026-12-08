using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEvYonetimi.Hafta3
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
			Console.WriteLine($"[BÝLDÝRÝM] {mesaj}");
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
			string durum = AcikMi ? "Açýk" : "Kapalý";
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
					throw new ArgumentOutOfRangeException(nameof(Parlaklik), "Parlaklýk deðeri 1 ile 100 arasýnda olmalýdýr.");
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
			return $"Parlaklýk: %{Parlaklik}";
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
					throw new ArgumentOutOfRangeException(nameof(HedefSicaklik), "Hedef sýcaklýk 16 ile 30 °C arasýnda olmalýdýr.");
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
			return $"Hedef Sýcaklýk: {HedefSicaklik} °C";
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

		public CihazYoneticisi(IBildirimServisi bildirimServisi)
		{
			_bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
		}

		public IslemSonucu CihazEkle(int kimlik, string ad, CihazTuru tur)
		{
			if (CihazBul(kimlik) != null)
			{
				return IslemSonucu.Hata($"{kimlik} kimliðine sahip bir cihaz zaten mevcut!");
			}

			if (string.IsNullOrWhiteSpace(ad))
			{
				return IslemSonucu.Hata("Cihaz adý boþ olamaz.");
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
			_bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} ({yeniCihaz.Tur}) sisteme eklendi.");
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
			_bildirimServisi.BildirimGonder($"{cihaz.Ad} açýldý.");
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
			_bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatýldý.");
			return IslemSonucu.Basari();
		}

		public IslemSonucu CihazAyarla(int kimlik, int deger)
		{
			Cihaz cihaz = CihazBul(kimlik);
			if (cihaz == null)
			{
				return CihazBulunamadi(kimlik);
			}

			if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
			{
				return IslemSonucu.Hata($"'{cihaz.Ad}' ({cihaz.Tur}) ayarlanabilir bir cihaz deðildir.");
			}

			try
			{
				ayarlanabilirCihaz.AyarYap(deger);
			}
			catch (ArgumentOutOfRangeException ex)
			{
				return IslemSonucu.Hata(ex.Message);
			}

			_bildirimServisi.BildirimGonder($"{cihaz.Ad} ayarlandý. ({ayarlanabilirCihaz.AyarBilgisi()})");
			return IslemSonucu.Basari();
		}

		private static IslemSonucu CihazBulunamadi(int kimlik)
		{
			return IslemSonucu.Hata($"{kimlik} kimliðine sahip bir cihaz bulunamadý.");
		}
	}

	class Program
	{
		static void Main(string[] args)
		{
			Console.OutputEncoding = System.Text.Encoding.UTF8;

			IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
			CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

			yonetici.CihazEkle(1, "Salon Avizesi", CihazTuru.Lamba);
			yonetici.CihazEkle(2, "Yatak Odasý Klimasý", CihazTuru.Klima);
			yonetici.CihazEkle(3, "Giriþ Kamerasý", CihazTuru.GuvenlikSistemi);

			while (true)
			{
				Console.WriteLine("\n--- AKILLI EV CÝHAZ YÖNETÝMÝ ---");
				Console.WriteLine("1. Cihazlarý Listele");
				Console.WriteLine("2. Yeni Cihaz Ekle");
				Console.WriteLine("3. Cihaz Aç");
				Console.WriteLine("4. Cihaz Kapat");
				Console.WriteLine("5. Cihaz Ayarý Yap (Parlaklýk / Hedef Sýcaklýk)");
				Console.WriteLine("0. Çýkýþ");
				Console.Write("Seçiminiz: ");

				string secim = Console.ReadLine();
				Console.WriteLine();

				switch (secim)
				{
					case "1":
						IReadOnlyList<Cihaz> cihazlar = yonetici.CihazlariListele();
						if (cihazlar.Count == 0)
						{
							Console.WriteLine("Sistemde kayýtlý cihaz bulunmuyor.");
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
						if (!SayiOku("Cihaz Kimliði (ID): ", "Geçerli bir sayýsal kimlik giriniz.", out int yeniId))
						{
							break;
						}

						Console.Write("Cihaz Adý: ");
						string ad = Console.ReadLine();

						if (!SayiOku("Cihaz Türü seçiniz (0: Lamba, 1: Klima, 2: GuvenlikSistemi): ", "Geçersiz cihaz türü.", out int turSecim))
						{
							break;
						}

						HataVarsaYaz(yonetici.CihazEkle(yeniId, ad, (CihazTuru)turSecim));
						break;

					case "3":
						if (SayiOku("Açmak istediðiniz cihazýn Kimliði (ID): ", "Geçerli bir sayýsal kimlik giriniz.", out int acId))
						{
							HataVarsaYaz(yonetici.CihazAc(acId));
						}
						break;

					case "4":
						if (SayiOku("Kapatmak istediðiniz cihazýn Kimliði (ID): ", "Geçerli bir sayýsal kimlik giriniz.", out int kapatId))
						{
							HataVarsaYaz(yonetici.CihazKapat(kapatId));
						}
						break;

					case "5":
						if (!SayiOku("Ayar yapmak istediðiniz cihazýn Kimliði (ID): ", "Geçerli bir sayýsal kimlik giriniz.", out int ayarId))
						{
							break;
						}

						if (!SayiOku("Yeni deðeri giriniz (Lamba: parlaklýk 1-100 | Klima: sýcaklýk 16-30 °C): ", "Geçerli bir sayýsal deðer giriniz.", out int yeniDeger))
						{
							break;
						}

						HataVarsaYaz(yonetici.CihazAyarla(ayarId, yeniDeger));
						break;

					case "0":
						Console.WriteLine("Çýkýþ yapýlýyor...");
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