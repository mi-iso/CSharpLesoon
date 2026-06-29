//第四回　計算
int a = 10;
int b = 5;

int answer = a + b;
Console.WriteLine(answer);

Console.WriteLine(a - b);

Console.WriteLine(a * b);

Console.WriteLine(20 / 4);

Console.WriteLine(10 % 3);

int price = 300;
int tax = 30;
int total = price + tax;
Console.WriteLine(total);

//実践
Console.Write("一つ目の数字：");
int num1=int.Parse(Console.ReadLine());

Console.Write("二つの数字：");
int num2=int.Parse(Console.ReadLine());

int sum = num1 + num2;
Console.WriteLine("合計は" + sum + "です");

//平均点
Console.Write("国語：");
int japanese=int.Parse(Console.ReadLine());

Console.Write("数学");
int math = int.Parse(Console.ReadLine());

int avrage = (japanese + math) / 2;

Console.WriteLine("平均点：" + avrage + "です");


//課題
Console.Write("一つ目の商品の値段：");
int price1 = int.Parse(Console.ReadLine());

Console.Write("二つ目の商品の値段");
int price2 = int.Parse(Console.ReadLine());

sum = price1 + price2;
Console.WriteLine("合計金額は" + sum + "円です");





/*POINT
 *%あまりは出力は余りしか出ない
 *１０％３は　出力１になる
 *小数を出力したい場合はdoubleを使う
 */

Console.WriteLine("GitHubtテスト");