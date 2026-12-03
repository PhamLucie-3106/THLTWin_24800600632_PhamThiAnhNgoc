
Console.OutputEncoding = System.Text.Encoding.UTF8;

int a = 0, b = 0, c = 0;

Console.WriteLine("Nhập số a: ");
//a = int.Parse(Console.ReadLine());
bool checkA= int.TryParse(Console.ReadLine(), out a);

Console.WriteLine("Nhập số b: ");
//b = int.Parse(Console.ReadLine());
bool checkB = int.TryParse(Console.ReadLine(), out b);

Console.WriteLine("Nhập số c: ");
//c = int.Parse(Console.ReadLine());
bool checkC = int.TryParse(Console.ReadLine(), out c);

if ( checkA == true && checkB == true && checkC == true ) 
{
    //Tổng
    int sum = a + b + c;
    Console.WriteLine($"Tổng 3 số: {sum}");

    //Avg
    int avg = (a + b + c) / 3;
    Console.WriteLine($"Tổng 3 số: {avg}");

    //MAX
    int max = a;
    if (b > max)
    {
        max = b;
    }
    if (c > max)
    {
        max = c;
    }
    Console.WriteLine($"Max trong 3 số: {max}");

}else
{
    Console.WriteLine("Nhập sai dữ liệu. Chỉ nhận số");
}   



