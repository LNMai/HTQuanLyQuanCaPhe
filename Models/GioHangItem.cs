namespace HTQuanLyQuanCaPhe.Models 
{    
    public class GioHangItem
    {
        public int MaSp { get; set; }
        public string TenSp { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public string Anh { get; set; }
        public decimal ThanhTien => Gia * SoLuong;
    }

    // Models/GioHangViewModel.cs
    public class GioHangViewModel
    {
        public List<GioHangItem> SanPhams { get; set; } = new List<GioHangItem>();
        public int TongSoLuong => SanPhams.Sum(x => x.SoLuong);
        public decimal TongTien => SanPhams.Sum(x => x.ThanhTien);
    }
}
