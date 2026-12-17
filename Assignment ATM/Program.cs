using ConsoleTables;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;   //建立Mimekit插件
using System;
using System.Collections.Generic;


int Balance = 1000; //设置余额
int Minbalance = 20; //设置最低余额

List<string> TransactionHistory = new List<string>(); //交易记录
int Loginattempts = 0;
const int Maxloginattempts = 3; //登入失败次数限制

string SenderEmail = "chongcunyip@gmail.com";
string appPassword = "dcvusqsmijypgzgw";
string Receiver = "chongcunyip@gmail.com";

string RealCardNo = "123456";
string PIN = "123456";

while (true)
{
    Console.WriteLine($"\n{new string('=', 10)} Welcome to the ATM {new string('=', 10)}");//( "\n"是换行)  (‘=’的次数) (title变量) 

    //输入你的卡号和密码
    Console.WriteLine("Enter your card numbers：");
    string EnterCardNo = Console.ReadLine();

    Console.WriteLine("Enter Your PIN：");
    string EnteredPin = Console.ReadLine();
    Console.Clear();



    if (EnterCardNo == RealCardNo && EnteredPin == PIN) //   如果密码和卡号等于123456就执行代码 “&&”是两边必须是true不能有false
    {
        Console.WriteLine("Login Successful!!!"); //  授权登入
        Console.WriteLine("Press any key to continue..."); //按任意键继续
        Console.ReadKey();

        while (true) //无限循环 菜单
        {
            Console.Clear();

            //生成表格
            var Table = new ConsoleTable("Option", "Description");
            Table.AddRow("1", "Check Balance"); //查看余额
            Table.AddRow("2", "Deposit"); // 查看存款
            Table.AddRow("3", "Withdraw"); // 提款
            Table.AddRow("4", "Change Pin"); // 更换密码
            Table.AddRow("5", "Transfer"); // 提取
            Table.AddRow("6", "View Transaction History"); //查看交易历史记录
            Table.AddRow("7", "Search Transactions"); //搜索历史记录
            Table.AddRow("8", "Exit");

            //标题居中显示
            string MenuTitle = "ATM MENU";
            int ConsoleWidth = 35; //设置多少宽度
            int Padding = (ConsoleWidth - MenuTitle.Length) / 2;  //"consolewidth-menutitle.length"是计算剩余空白的宽度除以2，得到左边要加的空格数。
            Console.WriteLine(new string(' ', Math.Max(0, Padding)) + MenuTitle); //(Math.Max(0,padding)保证不会出现负数空格
            Console.WriteLine(); //打印到控制台

            Table.Write();

            Console.WriteLine("\nEnter Your Choice(1-8)"); //让用户选择
            string Choice = Console.ReadLine(); //让用户选择哪个变量
            Console.Clear();

            {
                if (Choice == "1") //如果选择 "1"
                {
                    ShowBalance(Balance);

                }
                else if (Choice == "2") //如果选择 "2"
                {

                    Balance = Deposit(Balance, TransactionHistory);

                }
                else if (Choice == "3") //如果选择 "3"
                {

                    Balance = Withdraw(Balance, TransactionHistory, Minbalance);

                }
                else if (Choice == "4") //如果选择"4"
                {
                    PIN = ChangePin(PIN, TransactionHistory);

                }
                else if (Choice == "5") //如果选择"5"
                {
                    Balance = Transfer(Balance, TransactionHistory, Minbalance);

                }
                else if (Choice == "6") //如果选择"6"
                {
                    ViewHistory(TransactionHistory);
                    BackToMenu();

                }
                else if (Choice == "7") //如果选择"7"
                {
                    SearchTransactions(TransactionHistory);
                    BackToMenu();
                }
                else if (Choice == "8") //如果选择"8"
                {
                    Console.WriteLine("Logging Out...");
                    Console.Clear();
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Choice.Try again.");
                    Console.ReadKey();
                    BackToMenu();
                }

            }
        }
    }
    else //这里是登入限制代码
    {
        Loginattempts++;  //每次登入失败,"loginattempts"就会增加1,用来记录用户已经尝试过几次。
        Console.WriteLine($"Invalid Card No or PIN ({Loginattempts}/{Maxloginattempts})"); //输出提示,告诉用户的卡号或PIN错误,同时显示已经显示尝试次数
        if (Loginattempts >= Maxloginattempts)
        {
            Console.WriteLine("Too many failed attempts. Exiting...");
            Environment.Exit(0);
        }
        else
        {
            Console.WriteLine("Press Enter to try again.");
            Console.ReadLine();
            Console.Clear();
        }
    }
}

void ShowBalance(int CurrentBalance)
{
    Console.Clear();
    var BalanceTable = new ConsoleTable("Account Info", "Details"); //创建一个“表格对象”，第一列标题是“AccountInfo”，第二列标题是“Details”。
    BalanceTable.AddRow("Current Balance", $"RM{CurrentBalance}"); //在表格里添加一行,第一列"current Balance"格式化成"RM1000"这样显示
    BalanceTable.Write();
    BackToMenu();
}
int Deposit(int CurrentBalance, List<string> History)
//函数    //输入函数             //保存交易记录
{
    Console.WriteLine("\n=== Deposit Menu ===");
    Console.WriteLine("1. RM50");
    Console.WriteLine("2. RM100");
    Console.WriteLine("3. RM200");
    Console.WriteLine("4. RM300");
    Console.WriteLine("5. RM500");
    Console.WriteLine("6. Custom Amount");
    Console.Write("Selecy your option (1-6):");
    string Choice = Console.ReadLine();

    int amount = 0;

    switch (Choice)
    {
        case "1": amount = 50; break;
        case "2": amount = 100; break;
        case "3": amount = 200; break;
        case "4": amount = 300; break;
        case "5": amount = 500; break;
        case "6":
            Console.WriteLine("Enter your custom deposit amount:");
            if (!int.TryParse(Console.ReadLine(), out amount) || amount <= 0)//确保不会崩溃,如果amount大于0,等于不是负数
            {
                Console.WriteLine("Invalid input,Please enter a number.");
                BackToMenu();
                return CurrentBalance; //提前结束函数
            }
            break;
        default:
            Console.WriteLine("Invalid Option");
            BackToMenu();
            return CurrentBalance;
    }


    CurrentBalance += amount; //把用户存入的金额,加到当前的金额
    History.Add($"{DateTime.Now},Deposit,RM{amount}"); //保存到交易记录里,"DateTime"记录交易时间,"Depost"交易类型，"RM{amount"交易金额

    var BalanceTable = new ConsoleTable("Account Info", "Details"); //创建新的"表格对象"Balancetable,表头为"Account Info"和"Details".
    BalanceTable.AddRow("Deposit Successful", $"RM{amount}");
    BalanceTable.AddRow("Current Balance", $"RM{CurrentBalance}"); //第一列是"Cunrrent Balance"显示信息类型
    BalanceTable.Write();

    SendTransactionEmail(Receiver, History, "Deposit");

    BackToMenu();
    return CurrentBalance; //反馈新的余额

}

int Withdraw(int CurrentBalance, List<string> History, int MinBalance)
{
    Console.WriteLine("\n=== Withdrawal Menu ===");
    Console.WriteLine("1. RM50");
    Console.WriteLine("2. RM100");
    Console.WriteLine("3. RM200");
    Console.WriteLine("4. RM300");
    Console.WriteLine("5. RM500");
    Console.WriteLine("6. Custom Amount");
    Console.Write("Select your option (1-6):");
    string Choice = Console.ReadLine();

    int amount = 0; //这个用户选的取款金额

    switch (Choice)
    {
        case "1": amount = 50; break;
        case "2": amount = 100; break;
        case "3": amount = 200; break;
        case "4": amount = 300; break;
        case "5": amount = 500; break;
        case "6":
            Console.Write("Enter custom withdrawal amount：");
            if (!int.TryParse(Console.ReadLine(), out amount) || amount <= 0) //TryParse()...负责尝试把文字转换成数字
            {
                Console.WriteLine("Invalid input.Withdrawal cancelled.");
                BackToMenu();
                return CurrentBalance;
            }
            break;
        default: //输入错误处理
            Console.WriteLine("Invalid option.");
            BackToMenu();
            return CurrentBalance;

    }

    if (amount > CurrentBalance - Minbalance) //防止提款超过金额
    {
        Console.WriteLine("Withdrawal balance exceeded, withdrawal failed");//提款余额超出，提款失败
    }
    else
    {
        CurrentBalance -= amount; //提款就是减掉你的余额，所以是减掉提款金额
        History.Add($"{DateTime.Now},Withdraw,RM{amount}");

        var ResultTable = new ConsoleTable("Transaction", "Details");
        ResultTable.AddRow("Withdrawal Successful", $"Amount: RM{amount}");
        ResultTable.AddRow("Current Balance", $"RM{CurrentBalance}");
        ResultTable.Write();

        SendTransactionEmail(Receiver, History, "Withdraw");
    }
    BackToMenu();
    return CurrentBalance; //反馈新的余额
}

string ChangePin(string CurrentPin, List<string> History) //更换密码首先就是需要确认“旧密码”
{
    Console.WriteLine("Enter your current PIN");
    string OldPin = Console.ReadLine(); //先创建一个旧密码变量

    if (OldPin != CurrentPin) //"!=" 只要答案不相同就是会执行,所以第一行要先填入错误登入
    {
        Console.WriteLine("Incorrect password,please try again");
        BackToMenu();
        return CurrentPin; //不修改所以return回一样的结果
    }

    Console.WriteLine("Enter your new password,(letters or numbers,must be 6 characters):");
    string NewPin = Console.ReadLine(); //创建新密码的变量

    if (NewPin.Length != 6)
    {
        Console.WriteLine("Invalid PIN length.Your PIN must be exactly 6 characters");
        BackToMenu();
        return CurrentPin;
    }

    bool isValid = true; //bool变量
    foreach (char c in NewPin) //一个一个检查NewPin字符串的每一个字母
    {
        if (!char.IsLetterOrDigit(c))//char.IsLetterOrDigit(c)是一个内建函数
        {
            isValid = false;
            break;
        }
    }

    if (!isValid)
    {
        Console.WriteLine("PIN can only contain letters (A-Z) or numbers (0-9).");
        BackToMenu();
        return CurrentPin;
    }
    Console.WriteLine("Confirm your new password");
    string ConfirmPassword = Console.ReadLine();//创建"确认新密码"的变量

    if (NewPin != ConfirmPassword) //检查旧密码和新密码相同不相同
    {
        var FailTable = new ConsoleTable("Transaction", "Details");
        FailTable.AddRow("PIN Mismatch", "PIN change Failed");
        FailTable.Write();

    }
    else
    {
        Console.WriteLine("PIN changed successfully!");
        History.Add($"{DateTime.Now},Change PIN,Success");
        CurrentPin = NewPin;
    }

    BackToMenu();
    return CurrentPin;//返回新的密码
}

int Transfer(int Currentbalance, List<string> History, int MinBalance)//创建"转账"变量
{
    Console.WriteLine("Enter Receiver Account Number:"); //输入收款账号
    string ReceiverAccount = Console.ReadLine();

    Console.WriteLine("Enter amount to Transfer："); //输入需要转账的目标账号
    int amount;
    if (!int.TryParse(Console.ReadLine(), out amount)) //确保不会崩溃
    {
        Console.WriteLine("Invalid input.Please enter a number.");
        return Currentbalance;
    }

    if (amount <= 0) //检查是否有输入复数或0
    {
        Console.WriteLine("Invalid amount,please try again");
    }
    else if (amount > Currentbalance - MinBalance)  //余额不足
    {
        Console.WriteLine("Amount exceeds,please try again");
    }
    else //转账
    {
        Currentbalance -= amount;//从自己的账户扣除
        Console.WriteLine($"Successfully transferred RM{amount} to account {ReceiverAccount}");
        History.Add($"{DateTime.Now},Transfer,RM{amount}");

        SendTransactionEmail(Receiver, History, "Transfer");
    }
    BackToMenu();
    return Currentbalance; //更新余额
}
void ViewHistory(List<string> History) //创建变量+
{

    if (History.Count == 0) //如果没有什么交易记录
    {
        Console.WriteLine("No transactions found");
        return;
    }

    var Table = new ConsoleTable("Date", "Description", "Amount");
    foreach (var item in History)
    {
        var Data = item.Split(",");
        if (Data.Length >= 3)
        {
            Table.AddRow(Data[0], Data[1], Data[2]);
        }
    }
    Table.Write();
}

void SearchTransactions(List<string> History)
{
    if (History.Count == 0) //检查看是否有交易记录
    {
        Console.WriteLine("No transactions found.");
        return;
    }

    Console.WriteLine("\n=== Search Transactions ==="); //让用户选择要查看哪一类交易
    Console.WriteLine("1. Deposit");
    Console.WriteLine("2. Withdraw");
    Console.WriteLine("3. Transfer");
    Console.WriteLine("4. Change PIN");
    Console.WriteLine("5. All");
    Console.WriteLine("Select your option (1-5): ");
    string Choice = Console.ReadLine();


    string Keyword = Choice switch //把选择的数字转换为关键字
    {
        "1" => "Deposit",
        "2" => "Withdraw",
        "3" => "Transfer",
        "4" => "Change PIN",
        "5" => "",
        _ => "" //是默认值,表示输入不在1-5之间时的情况
    };

    Console.Clear();

    var Table = new ConsoleTable("Date", "Description", "Amount");
    bool Found = false; //bool 用来储存true和false的等于是true和false的字串符 

    foreach (var Record in History)  //用foreach遍历history列表里所有的交易记录
    {
        if (Record.ToLower().Contains(Keyword.ToLower()) || string.IsNullOrEmpty(Keyword))//小写,Contains keyword会检查这条交易记录的文字里，是否包含用户输入的关键字
        {
            var Data = Record.Split(",");
            if (Data.Length >= 3) //拆分成三个部分并添加到表格
            {
                Table.AddRow(Data[0], Data[1], Data[2]);
                Found = true; //至少找到一笔符合的记录
            }
        }
    }
    if (!Found) //检查到有没有找到结果,这是ternary operator(三元运算符)
    {
        Console.WriteLine("No matching transactions found");
    }
    else
    {
        Console.WriteLine($" === Showing {(string.IsNullOrEmpty(Keyword) ? "All" : Keyword.ToUpper())} Transactions ===\n");
        Table.Write(); //如果Keyword是空的就是"all"否则用Keyword。ToUpper()转换成大写字母

    }
}
void BackToMenu()
{
    Console.WriteLine("\nPress any key to return to menu...");
    Console.ReadKey();
}

void SendTransactionEmail(string Receiver, List<string> History, string Title)
{
    try
    {   //建立邮箱对象
        var Message = new MimeMessage(); //MimeMessage是一封邮箱完整的结构
        Message.From.Add(new MailboxAddress("ATM System", SenderEmail)); //From：发信人（"ATM System"名字+邮箱)
        Message.To.Add(MailboxAddress.Parse(Receiver)); //To:收信人：(你传进来的receiver)
        Message.Subject = $"ATM Transaction: {Title}"; //Subject:邮箱标题


        string HtmlBody = @"
        <html>
        <head>
          <meta charset='UTF-8'>
          <style>
            body {
              font-family:Arial,sans-serif;  
              background-color:#f9f9f9;
              padding:20px;
            }
            
            h2{
            color:#1a73e8;
            text-align:center;
            }

            table {
              margin:auto;
              width:80%;
              border-collapse:collapse;
              box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            }
  
            thead {
              background:#1a73e8;
              color:white;
            }

            th,td {
              border: 1px solid #ddd;
              padding:8px;
              text-align:center;
            }

            tr:nth-child(even){
              background-color:#f2f2f2;
             }
            p {
              text-align:center;
              margin-top:20px;
              color:#555;
            }
           </style>
          </head>
         <body>
          <h2> ATM Transaction Record </h2>
          <table> 
            <thead>
              <tr><th> Date </th><th> Description </th><th> Amount </th></tr>
            </thead>
            <tbody>";

        foreach (var item in History) //history就是List<string>,使用foreach循环,让item一次代表history里的每一条记录
        {
            var Data = item.Split(',');//Split（',')会用“逗号”把字符串拆成几部分
            if (Data.Length >= 3) //安全检查性,可能某个记录格式不完整,避免崩溃.
                HtmlBody += $"<tr><td> {Data[0]} </td><td> {Data[1]} </td><td> {Data[2]} </td></tr>";
            //动态拼接HTML表格,把当前交易记录转成一行<tr>表格HTML代码,并加进htmlbody
            //"2025-10-28","Deposit","RM1000"
        }
        //<style>：定义样式
        //<table>表格显示的交易记录
        //<tr> 一行
        //<th> 表头(data，Description，Amount)
        //<td> 单元格数据 (列如日期,金额)
        //结尾补上HTML标签
        HtmlBody += @" 
            </tbody>
         </table>
         <p style='text-align: center; margin-top: 20px;'>
           Thank you for using our ATM system.
         </p>
        </body>
        </html>";

        var BodyBuilder = new BodyBuilder { HtmlBody = HtmlBody }; //BodyBuilder是MailKit提供的一个"邮件内容构建器"
        Message.Body = BodyBuilder.ToMessageBody(); //ToMessageBody()会转换成邮件能识别的格式

        using var smtp = new SmtpClient(); //创建一个MailKit的SmtpClinet对想，负责和Gmail服务器通信
        smtp.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
        //            Gmail的发信服务器  "587"是Gmail的SMTP端口(TLS安全传输) SecureSocketOptions.StarTls用来加密连接(比明文安全很多)             
        smtp.Authenticate(SenderEmail, appPassword); //appPassword:应用专用密码
        smtp.Send(Message); //把真正的邮箱送出去的命令

        smtp.Disconnect(true);//表示安全地关闭链接(释放资源)
        Console.WriteLine("Transaction email sent successfully!"); //确认发送成功
    }
    catch (Exception ex)//错误捕捉
    {
        Console.WriteLine("Error sending email: " + ex.Message);
    }
}
//try...catch是用来捕捉程序运行时可能发生的错误(异常/Exception)
//ex是错误对象