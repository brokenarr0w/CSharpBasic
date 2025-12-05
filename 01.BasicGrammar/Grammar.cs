namespace Basic._01.BasicGrammar;

internal static class Grammar
{
    public static void ConsoleIo()
    { 
        //代码折叠块 以 #region 开始，以 #endregion 结束
        #region 控制台输出
        // 控制台输出 他俩区别是句尾有无\n
        Console.Write("我是Write函数");
        Console.WriteLine("我是WriteLine函数");
        #endregion

        #region 控制器输入
        // 输入 ReadKey是读一个按键 ReadLine是读一行
        Console.ReadKey();
        Console.ReadLine();
        #endregion
    }
    public static void Variable()
    {
        #region 基本变量类型
        byte a = 127;
        sbyte b = -128; // sbyte 负数范围 -128 ~ 127
        int c = 2147483647;
        short d = -32768;
        long l = 9223372036854775807;
        char e = 'a';
        float f = 1.0f;
        double g = 1.0;
        decimal m = 1.0m;
        string h = "hello world";
        bool k = true;
        //u = unsigned 无符号 会比常规的符号数多一个符号位用来存储正数
        uint i = 4294967295;
        const int j = 10; // 常量 在栈中分配
        #endregion

        #region 常规转义字符
        // \n 换行 \t 缩进 \r 回车 \' 单引号 \"; 双引号 \a 响铃 \b 退格 \f 换页 \v 垂直制表符 \0 空字符 \x41 十六进制 \u0041 十进制 \U00000041 八进制
        string str = "hello \n world \t \r \' \"; \a \b \f \v \0 \x41 \u0041 \U00000041";
        
        #endregion

        #region 变量间的隐式转换
        //和其他语言一样，C#也支持隐式转换，具体规则：
        // 1. 数字之间只能小转大，如int转long，而整数和浮点数互转会丢失精度
        // 2. 字符由于是ascii码，能隐式转换成数字，但数字不能隐式转换为字符
        char ch  = 'a';
        int number = 1;
        long longNumber = 100;
        longNumber = number;
        number = ch;

        #endregion

        #region 显式转换

        char num = (char)1;
        // Parse 转换字符串为指定类型
        // 使用方法：变量类型.Parse(字符串)
        int num2 = int.Parse("1");
        char ch2 = char.Parse("a");
        // var自动推导类型
        var num3 = int.Parse("1");
        // Convert 准确匹配转换
        var num4 = Convert.ToInt32("1");
        var num5 = Convert.ToChar("a");
        // 和Java类似，ToString函数会在字符串拼接时自动调用
        var num6 = Convert.ToString(1);
        #endregion
    }
    public static void Exception()
    {
        #region 异常捕获
        // 和ts一样，c#也支持可空运算符，即 ?
        try
        {
            string? testStr = Console.ReadLine();
            int testNum = int.Parse(testStr);
            Console.WriteLine(testNum);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            Console.WriteLine("捕获异常");
            throw;
        }
        finally
        {
            Console.WriteLine("最后执行finally");
        }
        #endregion
    }
    public static void ControlFlow()
    {
        #region 流程控制
        // if else
        int a = 1;
        if (a == 1)
        {
            Console.WriteLine("a == 1");
        }
        else if (a == 2)
        {
            Console.WriteLine("a == 2");
        }
        else
        {
            Console.WriteLine("a != 1 && a != 2");
        }
        // switch case
        switch (a)
        {
            case 1: break;
        }
        // while
        while (a < 10)
        {
            Console.WriteLine(a);
            a++;
        }
        // do while
        do
        {
            a++;
        } while (a < 20);
        //  for
        for (int i = 0; a < 40; i++)
        {
            Console.WriteLine(i);
            a++;
        }
        #endregion
    }
    public static void Operator()
    {
        #region 运算符
        // + - * / %
        int a = 1;
        int b = 2;
        int c = a + b;
        // += -= *= /= %=
        a += b;
        // ++ --
        a++;
        // & | ^ << >>
        a &= b;
        // && || !
        bool isTrue = true;
        bool isFalse = false;
        bool isTrueAndFalse = isTrue && isFalse;
        // ? :
        int d = a > b ? a : b;
        // ?? 在??之前如果为null，则返回后面的值
        string? testStr = null;
        string testStr2 = testStr ?? "hello world";
        #endregion
    }
}