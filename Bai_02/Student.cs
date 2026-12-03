using System;
using System.Collections.Generic;
using System.Text;

namespace Bai_02
{
    internal class Student
    {
       public string masv { get; set; }
        public string hoten { get; set; }
        public string khoa { get; set; }
        public double dtb { get; set; }
        public string? sdt { get; set; }
        public object HoTen { get; internal set; }

        public Student(string masv, string hoten, string khoa, double dtb, string? sdt)
        {
            this.masv = masv;
            this.hoten = hoten;
            this.khoa = khoa;
            this.dtb = dtb;
            this.sdt = sdt;
        }
        public override string ToString()
        {
            return $"Mã sinh viên: {masv}, Họ tên: {hoten}, Khoa: {khoa}, Điểm trung bình: {dtb}, Số điện thoại: {sdt}";
        }
    }
}
