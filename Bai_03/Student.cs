namespace Bai_03;

internal class Student : Person
{
    public double dtb { get; set; }
    public string? sdt { get; set; }

    public Student(string masv, string hoten, string khoa, double dtb, string? sdt)
        : base(masv, hoten, khoa)
    {
        this.dtb = dtb;
        this.sdt = sdt;
    }

    public override string ToString()
    {
        string hienThiSdt = string.IsNullOrWhiteSpace(sdt) ? "Không có" : sdt;
        return $"Mã sinh viên: {MaSo}, Họ tên: {HoTen}, Khoa: {Khoa}, Điểm trung bình: {dtb:0.00}, Số điện thoại: {hienThiSdt}";
    }
}