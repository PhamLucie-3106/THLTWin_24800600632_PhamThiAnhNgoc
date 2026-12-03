Console.WriteLine("Chương trình đoán số");
Random random = new Random();
int targetNumber = random.Next(100, 999);
string targetString = targetNumber.ToString();

int attemp = 1, MAX_GUESS = 7;
string guess, feedback = "";
while (feedback != "+++" && attemp <= MAX_GUESS)
{
    Console.Write("Lần đoán thứ {0}: ", attemp);
    guess = Console.ReadLine();
    feedback = GetFeedback(targetString, guess);
    Console.WriteLine("Phản hồi từ máy tính: {0}", feedback);
    attemp++;
}
Console.WriteLine("Người chơi đã đoán {0} Lần. Trò chơi kết thúc!", attemp - 1);
if(attemp > MAX_GUESS)
{
    Console.WriteLine("Người chơi thua cuộc. Số cần đoán là {0}", targetNumber);
}else
{
    Console.WriteLine("Người chơi thắng cuộc!",attemp);
}
Console.ReadLine();

string GetFeedback(string target, string guess)
{
    string feesback = "";
    for(int i = 0; i < target.Length; i++)
    {
        if (target[i] == guess[i])
        {
            feedback += "+";
        }
        else if (target.Contains(guess[i].ToString()))
        {
            feedback += "?";
        }
    }
    return feedback;
}
