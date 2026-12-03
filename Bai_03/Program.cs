using Bai_03;
using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

List<Person> danhSach = new List<Person>();
bool tiepTuc = true;

while (tiepTuc)
{
    Console.WriteLine("\n===== QUAN LY SINH VIEN VA GIANG VIEN =====");
    Console.WriteLine("1. Them sinh vien");
    Console.WriteLine("2. Them giao vien");
    Console.WriteLine("3. Xuat danh sach sinh vien");
    Console.WriteLine("4. Xuat danh sach giao vien");
    Console.WriteLine("5. So luong tung danh sach (tong so sinh vien, tong so giao vien)");
    Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
    Console.WriteLine("7. Xuat danh sach giao vien co chuyen mon chua \"Lap trinh\"");
    Console.WriteLine("8. Xuat sinh vien co diem trung binh cao nhat va thuoc khoa \"CNTT\"");
    Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");

    string? luaChon = Console.ReadLine()?.Trim();

    switch (luaChon)
    {
        case "1":
            ThemSinhVien();
            break;
        case "2":
            ThemGiaoVien();
            break;
        case "3":
            XuatDanhSachSV(danhSach.OfType<Student>().ToList());
            break;
        case "4":
            XuatDanhSachGV(danhSach.OfType<Teacher>().ToList());
            break;
        case "5":
            ThongKeSoLuong();
            break;
        case "6":
            LocSinhVienCNTT();
            break;
        case "7":
            LocGiaoVienLapTrinh();
            break;
        case "8":
            SinhVienDiemCaoNhatCNTT();
            break;
        case "9":
            ThongKeXepLoai();
            break;
        case "0":
            tiepTuc = false;
            break;
        default:
            Console.WriteLine("=> Lua chon khong hop le!");
            break;
    }

    if (tiepTuc)
    {
        Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
        Console.ReadKey();
    }
}

bool IsTrungMaSo(string maSo)
{
    return danhSach.Any(p => p.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase));
}

string NhapMaSoKhongTrung()
{
    while (true)
    {
        Console.Write("Ma so: ");
        string maSo = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrEmpty(maSo))
        {
            Console.WriteLine("=> Ma so khong duoc de trong. Nhap lai!");
            continue;
        }

        if (IsTrungMaSo(maSo))
        {
            Console.WriteLine("=> Ma so da ton tai! Vui long nhap ma so khac.");
            continue;
        }

        return maSo;
    }
}

string NhapChuoiBatBuoc(string loiNhac)
{
    while (true)
    {
        Console.Write(loiNhac);
        string giaTri = (Console.ReadLine() ?? "").Trim();
        if (!string.IsNullOrEmpty(giaTri))
            return giaTri;

        Console.WriteLine("=> Khong duoc de trong. Vui long nhap lai!");
    }
}

double NhapDiemTB()
{
    while (true)
    {
        Console.Write("Diem trung binh (0.0 - 10.0): ");
        string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

        if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double diem)
            && !double.IsNaN(diem) && !double.IsInfinity(diem)
            && diem >= 0.0 && diem <= 10.0)
        {
            return diem;
        }

        Console.WriteLine("=> Diem trung binh phai la so trong khoang 0.0 den 10.0. Nhap lai!");
    }
}

void ThemSinhVien()
{
    Console.WriteLine("\n--- THEM SINH VIEN ---");
    string maSo = NhapMaSoKhongTrung();
    string hoTen = NhapChuoiBatBuoc("Ho ten: ");
    string khoa = NhapChuoiBatBuoc("Khoa: ");
    double diemTB = NhapDiemTB();

    Console.Write("So dien thoai (co the bo trong): ");
    string? sdtInput = Console.ReadLine()?.Trim();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput;

    danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("=> Them sinh vien thanh cong!");
}

void ThemGiaoVien()
{
    Console.WriteLine("\n--- THEM GIAO VIEN ---");
    string maSo = NhapMaSoKhongTrung();
    string hoTen = NhapChuoiBatBuoc("Ho ten: ");
    string khoa = NhapChuoiBatBuoc("Khoa: ");
    string chuyenMon = NhapChuoiBatBuoc("Chuyen mon: ");

    danhSach.Add(new Teacher(maSo, hoTen, khoa, chuyenMon));
    Console.WriteLine("=> Them giao vien thanh cong!");
}

void XuatDanhSachSV(List<Student> dsSV)
{
    Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
    if (!dsSV.Any())
    {
        Console.WriteLine("(Khong co sinh vien)");
        return;
    }

    foreach (var sv in dsSV)
    {
        Console.WriteLine(sv);
    }
}

void XuatDanhSachGV(List<Teacher> dsGV)
{
    Console.WriteLine("\n--- DANH SACH GIAO VIEN ---");
    if (!dsGV.Any())
    {
        Console.WriteLine("(Khong co giao vien)");
        return;
    }

    foreach (var gv in dsGV)
    {
        Console.WriteLine(gv);
    }
}

void ThongKeSoLuong()
{
    int tongSV = danhSach.OfType<Student>().Count();
    int tongGV = danhSach.OfType<Teacher>().Count();

    Console.WriteLine("\n--- SO LUONG TUNG DANH SACH ---");
    Console.WriteLine($"Tong so sinh vien: {tongSV}");
    Console.WriteLine($"Tong so giao vien: {tongGV}");
}

void LocSinhVienCNTT()
{
    var dsCNTT = danhSach
        .OfType<Student>()
        .Where(sv => sv.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase))
        .ToList();

    Console.WriteLine("\n--- SINH VIEN KHOA CNTT ---");
    XuatDanhSachSV(dsCNTT);
}

void LocGiaoVienLapTrinh()
{
    var dsGV = danhSach
        .OfType<Teacher>()
        .Where(gv =>
            gv.ChuyenMon.Contains("Lập trình", StringComparison.OrdinalIgnoreCase) ||
            gv.ChuyenMon.Contains("Lap trinh", StringComparison.OrdinalIgnoreCase))
        .ToList();

    Console.WriteLine("\n--- GIAO VIEN CHUYEN MON CHUA \"LAP TRINH\" ---");
    XuatDanhSachGV(dsGV);
}

void SinhVienDiemCaoNhatCNTT()
{
    var svCaoNhat = danhSach
        .OfType<Student>()
        .Where(sv => sv.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(sv => sv.dtb)
        .FirstOrDefault();

    Console.WriteLine("\n--- SINH VIEN KHOA CNTT CO DIEM TB CAO NHAT ---");
    if (svCaoNhat == null)
    {
        Console.WriteLine("(Khong co sinh vien thuoc khoa CNTT)");
        return;
    }

    Console.WriteLine(svCaoNhat);
}

string XepLoai(double diemTB)
{
    if (diemTB >= 9.0) return "Xuat sac";
    if (diemTB >= 8.0) return "Gioi";
    if (diemTB >= 6.5) return "Kha";
    if (diemTB >= 5.0) return "Trung binh";
    return "Yeu";
}

void ThongKeXepLoai()
{
    var dsSV = danhSach.OfType<Student>().ToList();
    Console.WriteLine("\n--- THONG KE THEO XEP LOAI HOC LUC ---");

    if (!dsSV.Any())
    {
        Console.WriteLine("(Khong co du lieu sinh vien)");
        return;
    }

    var thongKe = dsSV
        .GroupBy(sv => XepLoai(sv.dtb))
        .Select(g => new
        {
            XepLoai = g.Key,
            SoLuong = g.Count()
        });

    foreach (var item in thongKe)
    {
        Console.WriteLine($"Xep loai: {item.XepLoai,-15} | So luong: {item.SoLuong}");
    }
}