namespace reka.bet_web.ViewModels
{
    public class ProfileViewModel
    {
        public UserInfo UserInfo { get; set; } = null!;
        public List<CuzdanHareketleri> WalletHistory { get; set; } = null!;
        public List<Kupon> MyCoupons { get; set; } = null!;
    }

    public class UserInfo
    {
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Rol { get; set; } = null!;
        public decimal CuzdanBakiyesi { get; set; }
        public DateTime KayitTarihi { get; set; }
        public int ToplamKuponSayisi { get; set; }
        public int KazanilanKuponSayisi { get; set; }
        public int KaybedenKuponSayisi { get; set; }
        public decimal ToplamKazanc { get; set; }
        public decimal ToplamKayip { get; set; }
    }

    public class CuzdanHareketleri
    {
        public int HareketId { get; set; }
        public int KullaniciId { get; set; }
        public string IslemTipi { get; set; } = null!; // "Yatırma", "Çekme", "Bahis", "Kazanç"
        public decimal Tutar { get; set; }
        public DateTime HareketTarihi { get; set; }
        public string Aciklama { get; set; } = null!;
    }

    public class Kupon
    {
        public int KuponId { get; set; }
        public int KullaniciId { get; set; }
        public decimal BahisTutari { get; set; }
        public decimal ToplamOran { get; set; }
        public decimal? KazancTutari { get; set; }
        public string Durum { get; set; } = null!; // "Bekliyor", "Kazandı", "Kaybetti"
        public DateTime OlusturmaTarihi { get; set; }
        public List<KuponDetay> Detaylar { get; set; } = null!;
    }

    public class KuponDetay
    {
        public int KuponDetayId { get; set; }
        public int KuponId { get; set; }
        public int MacId { get; set; }
        public string MacAdi { get; set; } = null!; // "Team A vs Team B"
        public string Secim { get; set; } = null!; // "1", "X", "2"
        public decimal Oran { get; set; }
        public string Sonuc { get; set; } = null!; // "Bekliyor", "Doğru", "Yanlış"
    }
}
