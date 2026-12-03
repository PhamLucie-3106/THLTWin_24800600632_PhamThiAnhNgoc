using System;
using System.Collections.Generic;
using System.Text;

namespace Bai02_B1_QLSV_24800600632_PhamThiAnhNgoc
{
    internal class Student
    {
        public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
            DiemTB = diemTB;
            SoDienThoai = soDienThoai;
        }

        public String MaSo { get; set; }
        public String HoTen { get; set; }
        public String Khoa { get; set; }
        public double DiemTB { get; set; }
        public string? SoDienThoai { get; set; }

        public override string ToString()
        {
            return $"{MaSo} - {HoTen} - {Khoa} - DiemTB:{DiemTB:0.0}";
        }
    }
}
