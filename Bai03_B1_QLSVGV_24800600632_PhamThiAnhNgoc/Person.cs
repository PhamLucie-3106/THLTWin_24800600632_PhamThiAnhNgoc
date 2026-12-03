namespace Bai03_B1_QLSVGV_24800600632_PhamThiAnhNgoc
{
    public class Person
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }
        public object ChuyenMon { get; internal set; }
        public string V { get; }

        public Person(string maSo, string hoTen, string khoa, string chuyenMon)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
        }

        public Person(string v, string hoTen, string khoa)
        {
            V = v;
            HoTen = hoTen;
            Khoa = khoa;
        }
    }
}
