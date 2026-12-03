using System;
using System.Collections.Generic;
using System.Text;

namespace Bai_03
{
    internal class Person
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }

        public Person(string maSo, string hoTen, string khoa)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
        }

        public override string ToString()
        {
            return $"Ma so: {MaSo,-10} | Ho ten: {HoTen,-22} | Khoa: {Khoa,-10}";
        }
    }
}
