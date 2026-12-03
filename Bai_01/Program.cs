using Bai_01;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---CHƯƠNG TRÌNH ĐOÁN SỐ---");
Random random= new Random();
int so=random.Next(100,999);
string tg=so.ToString();
int att = 1, max = 7;
string g , feedback="";
while (feedback != "+++" && att <= max)
{
    Console.Write($"Lần đoán thứ {att}: ");
    g = Console.ReadLine();
    feedback = GetFeedback.GetFeed(tg, g);
    Console.WriteLine($"Kết quả đoán: {feedback}");
    att++;
}
Console.WriteLine($"Người chơi đã đoán {att-1} lần. Trò chơi kết thúc!");
if(att> max)
    Console.WriteLine($"Bạn đã thua! Số bí mật là: {tg}");
else
    Console.WriteLine($"Bạn đã thắng! Số bí mật là: {tg}");