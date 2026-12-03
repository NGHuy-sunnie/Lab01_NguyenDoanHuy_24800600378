Console.OutputEncoding = System.Text.Encoding.UTF8;
int a, b, c;
bool checkA, checkB, checkC;
do
{
    Console.Write("Nhập giá trị a:");
     checkA = int.TryParse(Console.ReadLine(), out a);
    Console.Write("Nhập giá trị b:");
     checkB = int.TryParse(Console.ReadLine(), out b);
    Console.Write("Nhập giá trị c:");
     checkC = int.TryParse(Console.ReadLine(), out c);
    if(!checkA || !checkB || !checkC)
        Console.WriteLine("Nhập sai giá trị, vui lòng nhập lại");
} while (!checkA || !checkB || !checkC);
//Tinh tong va tich 3 so:
int tong = a + b + c;
int tich = a * b * c;
Console.WriteLine($"Tổng và tích của 3 số là: {tong}, {tich}");
//Trung binh cong 
float tbc = (float)tong / 3;
Console.WriteLine($"Trung bình cộng của 3 số là: {tbc}");
//Tim min va max
int max = a;
if (max < b) max = b;
if (max < c) max = c;
int min = a;
if (min > b) min = b;
if (min > c) min = c;
Console.WriteLine($"Giá trị lớn nhất của 3 số là: {max}");
Console.WriteLine($"Giá trị nhỏ nhất của 3 số là: {min}");