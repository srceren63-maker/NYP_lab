using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEvYonetimi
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
			AcikMi = false; // Baþlangýçta kapalý
		}

		public virtual void Ac()
		{
			AcikMi = true;
			Console.WriteLine($"'{Ad}' (ID: {Kimlik}) açýldý.");
		}

		public virtual void Kapat()
		{
			AcikMi = false;
			Console.WriteLine($"'{Ad}' (ID: {Kimlik}) kapatýldý.");
		}

		public virtual void BilgileriGoster()
		{
			string durum = AcikMi ? "Açýk" : "Kapalý";
			string ekBilgi = this is IAyarlanabilir ayarlanabilir ? $" | {ayarlanabilir.AyarBilgisi()}" : "";
			Console.WriteLine($"[ID: {Kimlik}] Ad: {Ad} | Tür: {Tur} | Durum: {durum}{ekBilgi}");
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
			_parlaklik = 50; // Baþlangýç deðeri %50
		}

		public void AyarYap(int deger)
		{
			Parlaklik = deger;
			Console.WriteLine($"'{Ad}' lambasýnýn parlaklýðý %{Parlaklik} olarak ayarlandý.");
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
			_hedefSicaklik = 24; // Baþlangýç deðeri 24 °C
		}

		public void AyarYap(int deger)
		{
			HedefSicaklik = deger;
			Console.WriteLine($"'{Ad}' klimasýnýn hedef sýcaklýðý {HedefSicaklik} °C olarak ayarlandý.");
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

	class Program
	{
		static void Main(string[] args)
		{
			List<Cihaz> cihazlar = new List<Cihaz>
			{
				new Lamba(1, "Salon Avizesi"),
				new Klima(2, "Yatak Odasý Klimasý"),
				new GuvenlikSistemi(3, "Giriþ Kamerasý")
			};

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
						if (cihazlar.Count == 0)
						{
							Console.WriteLine("Sistemde kayýtlý cihaz bulunmuyor.");
						}
						else
						{
							foreach (var cihaz in cihazlar)
							{
								cihaz.BilgileriGoster();
							}
						}
						break;

					case "2":
						Console.Write("Cihaz Kimliði (ID): ");
						if (!int.TryParse(Console.ReadLine(), out int yeniId))
						{
							Console.WriteLine("Hata: Geçerli bir sayýsal kimlik giriniz.");
							break;
						}

						if (cihazlar.Any(c => c.Kimlik == yeniId))
						{
							Console.WriteLine($"Hata: {yeniId} kimliðine sahip bir cihaz zaten mevcut!");
							break;
						}

						Console.Write("Cihaz Adý: ");
						string ad = Console.ReadLine()?.Trim();
						if (string.IsNullOrEmpty(ad))
						{
							Console.WriteLine("Hata: Cihaz adý boþ olamaz.");
							break;
						}

						Console.WriteLine("Cihaz Türü seçiniz (0: Lamba, 1: Klima, 2: GuvenlikSistemi): ");
						if (!int.TryParse(Console.ReadLine(), out int turSecim) || !Enum.IsDefined(typeof(CihazTuru), turSecim))
						{
							Console.WriteLine("Hata: Geçersiz cihaz türü.");
							break;
						}

						Cihaz yeniCihaz = (CihazTuru)turSecim switch
						{
							CihazTuru.Lamba => new Lamba(yeniId, ad),
							CihazTuru.Klima => new Klima(yeniId, ad),
							CihazTuru.GuvenlikSistemi => new GuvenlikSistemi(yeniId, ad),
							_ => null
						};

						cihazlar.Add(yeniCihaz);
						Console.WriteLine("Cihaz baþarýyla eklendi (varsayýlan durum: Kapalý).");
						break;

					case "3":
						Console.Write("Açmak istediðiniz cihazýn Kimliði (ID): ");
						if (!int.TryParse(Console.ReadLine(), out int acId))
						{
							Console.WriteLine("Hata: Geçerli bir sayýsal kimlik giriniz.");
							break;
						}

						Cihaz acilacakCihaz = cihazlar.FirstOrDefault(c => c.Kimlik == acId);
						if (acilacakCihaz == null)
						{
							Console.WriteLine($"Hata: {acId} kimliðine sahip bir cihaz bulunamadý.");
						}
						else
						{
							acilacakCihaz.Ac();
						}
						break;

					case "4":
						Console.Write("Kapatmak istediðiniz cihazýn Kimliði (ID): ");
						if (!int.TryParse(Console.ReadLine(), out int kapatId))
						{
							Console.WriteLine("Hata: Geçerli bir sayýsal kimlik giriniz.");
							break;
						}

						Cihaz kapatilacakCihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kapatId);
						if (kapatilacakCihaz == null)
						{
							Console.WriteLine($"Hata: {kapatId} kimliðine sahip bir cihaz bulunamadý.");
						}
						else
						{
							kapatilacakCihaz.Kapat();
						}
						break;

					case "5":
						Console.Write("Ayar yapmak istediðiniz cihazýn Kimliði (ID): ");
						if (!int.TryParse(Console.ReadLine(), out int ayarId))
						{
							Console.WriteLine("Hata: Geçerli bir sayýsal kimlik giriniz.");
							break;
						}

						Cihaz ayarlanacakCihaz = cihazlar.FirstOrDefault(c => c.Kimlik == ayarId);
						if (ayarlanacakCihaz == null)
						{
							Console.WriteLine($"Hata: {ayarId} kimliðine sahip bir cihaz bulunamadý.");
							break;
						}

						if (ayarlanacakCihaz is not IAyarlanabilir ayarlanabilirCihaz)
						{
							Console.WriteLine($"Hata: '{ayarlanacakCihaz.Ad}' ({ayarlanacakCihaz.Tur}) ayarlanabilir bir cihaz deðildir.");
							break;
						}

						string istem = ayarlanacakCihaz is Lamba
							? "Yeni parlaklýk deðerini giriniz (1-100): "
							: "Yeni hedef sýcaklýðý giriniz (16-30 °C): ";

						Console.Write(istem);
						if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
						{
							Console.WriteLine("Hata: Geçerli bir sayýsal deðer giriniz.");
							break;
						}

						try
						{
							ayarlanabilirCihaz.AyarYap(yeniDeger);
						}
						catch (ArgumentOutOfRangeException ex)
						{
							Console.WriteLine($"Hata: {ex.ParamName} - {ex.Message}");
						}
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
	}
}