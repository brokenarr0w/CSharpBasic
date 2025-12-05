namespace Basic._01.BasicGrammar;

public class ConsoleGame
{
    // 配置常量
    const int Width = 40;
    const int Height = 40;
    bool result;
    
    //Boss属性类
    public class Boss
    {
        //绘制 boss坐标
        public int X;
        public int Y;
        public int MinAttack;
        public int MaxAttack;
        public int Hp;
        public bool IsDead;
        public string Icon;
        public Boss()
        {
            X = 10;
            Y = 10;
            MinAttack = 1;
            MaxAttack = 10;
            Hp = 100;
            Icon = "🐙";
            IsDead = false;
        }

        public void Draw()
        {
            if (Hp > 0)
            {
                Console.SetCursorPosition(X, Y);
                Console.Write(Icon);
            }
        }

        public void Clean()
        {
            //擦除boss
            Console.SetCursorPosition(X, Y);
            Console.Write("  ");
            //擦除提示
            Console.SetCursorPosition(3, 23);
            Console.Write("你已经战胜了恶龙，快去拯救公主吧       ");
            Console.SetCursorPosition(3, 25);
            Console.Write("                                        ");
            Console.SetCursorPosition(3, 27);
            Console.Write("                                        ");
            
            IsDead = true;
        }
    }
    public class Player
    {
        public int X;
        public int Y;
        public int MinAttack;
        public int MaxAttack;
        public int Hp;
        public bool IsFight;
        public string Icon;
        public Player()
        {
            X = 2;
            Y = 1;
            MinAttack = 1;
            MaxAttack = 10;
            Hp = 100;
            Icon = "🎾";
        }
        public void Draw()
        {
            
            Console.SetCursorPosition(X, Y);
            Console.Write(Icon);
        }
        /**
         * @param key 玩家输入
         * @param boss boss对象
         * @param x 玩家坐标x
         * @param y 玩家坐标y
         */
        public int Move(char key, Boss boss, int x, int y,Lady lady,bool isDead)
        {
            Console.SetCursorPosition(x, y);
            Console.Write(" ");
            int newX = x;
            int newY = y;
            if (!IsFight)
            {
                switch (key)
                {
                    case 'w':
                        newY = y - 1;
                        break;
                    // 玩家和boss宽度都为2
                    case 'a':
                        newX = x - 2;
                        break;
                    case 's':
                        newY = y + 1;
                        break;
                    case 'd':
                        newX = x + 2;
                        break;
                    case ' ':
                        if (boss.Hp > 0
                            && (x + 2 == boss.X || x - 2 == boss.X)
                            || (y + 1 == boss.Y || y - 1 == boss.Y))
                        {
                            IsFight = true;
                            return 0;
                        }

                        if (isDead
                            && (x + 2 == lady.x || x - 2 == lady.x)
                            || (y + 1 == lady.y || y - 1 == lady.y))
                        {
                            lady.Finish();
                            return 1;
                        }
                        break;
                }


                //边界检测
                if (newX < 1 || newX > Width - 1 || newY < 1 || newY > Height - 1)
                {
                    return 0;
                }

                // 玩家是否撞到了 boss
                if (newX == boss.X && newY == boss.Y)
                {
                    return 0;
                }
                //玩家是否撞到了公主
                if (newX == lady.x && newY == lady.y)
                {
                    return 0;
                }

                // 绘制玩家
                X = newX;
                Y = newY;
                Console.SetCursorPosition(X, Y);
                Console.Write(Icon);
            }

            return 0;
        }
    }

    public class Lady
    {
        public int x = 6;
        public int y = 5;
        public string Icon = "LL";
        public void Draw()
        {
            Console.SetCursorPosition(x, y);
            Console.Write(Icon);
        }

        public  void Finish()
        {
            // 游戏结束，显示对话
            Console.SetCursorPosition(3, 23);
            Console.Write("谢谢你救了我，我们在一起吧");
            Console.SetCursorPosition(3, 25);
            Console.Write("恭喜你，本次游戏得分为123分         ");
            Console.SetCursorPosition(3, 27);
            Console.Write("按任意键进入结算画面                                        ");
            Console.ReadKey(true);
        }
    }
    public void Init()
    {
        // 游戏初始化
        // 控制台基本配置
        Console.CursorVisible = false;
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Clear();
        Console.Title = "勇者斗恶龙";
        Console.SetWindowSize(Width, Height);
    }

    private void DrawWall()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        for (int i = 0; i < Width; i++)
        {
            Console.SetCursorPosition(i, 0);
            Console.Write("■");
            Console.SetCursorPosition(i, 20);
            Console.Write("■");
            Console.SetCursorPosition(i, Height - 1);
            Console.Write("■");

        }
        for (int i = 0; i < Height; i++)
        {
            Console.SetCursorPosition(0, i);
            Console.Write("■");
            Console.SetCursorPosition(Width - 1, i);
            Console.Write("■");

        }
    }
    /// <summary>
    /// 显示标题界面并处理用户输入。
    /// </summary>
    /// <returns>返回下一个场景的ID：2 (开始游戏) 或退出程序。</returns>
    private int ShowTitleScreen()
    {
        Console.Clear();
        Console.SetCursorPosition(Width - 20, Height / 7);
        Console.Write("勇者斗恶龙");
        
        int nowIdx = 0;
        while (true)
        {
            // 绘制菜单项
            Console.SetCursorPosition(Width - 19, Height / 7 + 2);
            Console.ForegroundColor = nowIdx == 0 ? ConsoleColor.Red : ConsoleColor.White;
            Console.Write("开始游戏");
            
            Console.SetCursorPosition(Width - 19, Height / 7 + 4);
            Console.ForegroundColor = nowIdx == 1 ? ConsoleColor.Red : ConsoleColor.White;
            Console.Write("退出游戏");
            
            // 处理玩家输入
            char key = Console.ReadKey(true).KeyChar; // 添加 true 使其不显示输入

            switch (key)
            {
                case 'w':
                    nowIdx--;
                    if (nowIdx < 0)
                    {
                        nowIdx = 1;
                    }
                    break;
                case 's':
                    nowIdx++;
                    if (nowIdx > 1)
                    {
                        nowIdx = 0;
                    }
                    break;
                // 玩家按下空格时对应逻辑
                case ' ':
                    switch (nowIdx)
                    {
                        case 0:
                            // 开始游戏
                            return 2;
                        case 1:
                            // 退出游戏
                            Environment.Exit(0);
                            break;
                    }
                    break;
            }
        }
    }

    private bool Fight(Player player, Boss boss)
    {
        Console.SetCursorPosition(3, 23);
        Console.WriteLine("你和Boss发生了战斗，按空格键开始战斗");
            while (true)
            {
                char key = Console.ReadKey(true).KeyChar;
                switch (key)
                {
                    case ' ':
                        Random random = new Random();
                        int attack = random.Next(player.MinAttack, player.MaxAttack);
                        if (boss.Hp - attack <= 0)
                        {
                            boss.Hp = 0;
                            return true;
                        }
                        boss.Hp -= attack;

                        Console.SetCursorPosition(3, 25);
                        // 如果降到个位数，则补0
                        Console.WriteLine("Boss的血量为{0,4}", boss.Hp);

                        if (boss.Hp > 0)
                        {
                            attack = random.Next(boss.MinAttack, boss.MaxAttack);
                            if (player.Hp - attack <= 0)
                            {
                                player.Hp = 0;
                                return false;
                            }
                            player.Hp -= attack;
                            Console.SetCursorPosition(3, 27);
                            // 如果降到个位数，则补0
                            Console.WriteLine("你当前的血量为{0,4}", player.Hp);

                        }


                        break;
                }
            }
    }
    public void Start()
    {
        // 初始化
        Init();
        int nowSceneId = 2;
        while (true)
        {
            switch (nowSceneId)
            {
                //标题界面
                case 1:
                    // 显示标题界面并返回下一个场景的ID
                    nowSceneId = ShowTitleScreen();
                    break;
                //游戏界面
                case 2:
                    Console.Clear();
                    Boss boss = new Boss();
                    Player player = new Player();
                    Lady lady = new Lady();
                    //检测玩家输入
                    while (true)
                    {
                        // 绘制游戏的墙
                        DrawWall();
                        if (!boss.IsDead)
                        {
                            boss.Draw();
                        }
                        else
                        {
                            lady.Draw();
                        }
                        player.Draw();
                        // 处理玩家输入 参数为true表示不显示输入
                        char key = Console.ReadKey(true).KeyChar;
                        if (Convert.ToBoolean(player.Move(key, boss, player.X, player.Y, lady, boss.IsDead)))
                        {
                            nowSceneId = 3;
                            break;
                        }
                        
                        if (!player.IsFight) continue;
                        result = Fight(player, boss);
                        if (!result)
                        {
                            nowSceneId = 3;
                            break;
                        }
                        player.IsFight = false;
                        //擦除boss
                        boss.Clean();


                    } 
                    break;
                //结束界面
                case 3:
                    while (true)
                    {
                        Console.Clear();
                        Console.SetCursorPosition(Width - 20, Height / 7);
                        Console.ForegroundColor = result ? ConsoleColor.Green : ConsoleColor.Red;
                        Console.WriteLine("勇者斗恶龙");
                        Console.SetCursorPosition(Width - 20, Height / 7 + 2);
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"游戏结束，你{(result ? "赢": "输")}了");
                    
                        Console.SetCursorPosition(Width - 20, Height / 7 + 4);
                        Console.WriteLine("按任意键重新开始");
                        char key = Console.ReadKey(true).KeyChar;
                        if (key != ' ')
                        {
                            nowSceneId = 1;
                            break;
                        }
                    }
                    break;
            }
        }
    }
}