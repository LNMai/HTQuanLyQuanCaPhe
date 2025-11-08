namespace HTQuanLyQuanCaPhe.Models
{
    public class GioHang
    {
        public List<GioHangItem> Items { get; set; } = new List<GioHangItem>();

        // Thêm sản phẩm vào giỏ
        public void Them(GioHangItem item)
        {
            var existing = Items.FirstOrDefault(x => x.MaSp == item.MaSp);
            if (existing != null)
                existing.SoLuong += item.SoLuong;
            else
                Items.Add(item);
        }

        // Xóa sản phẩm
        public void Xoa(int maSp)
        {
            var item = Items.FirstOrDefault(x => x.MaSp == maSp);
            if (item != null)
                Items.Remove(item);
        }

        // Tính tổng tiền
        public decimal TongTien()
        {
            return Items.Sum(x => x.ThanhTien);
        }
    }
}
