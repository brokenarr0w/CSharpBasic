namespace Basic._01.BasicGrammar;
/// <summary>
/// 这是AI帮我重构后的控制台游戏,没有怎么改过，只是能跑
/// </summary>
public class ConsoleGameAI
{
        // 配置常量
    private const int Width = 80;
    private const int Height = 80;
    
    // 随机数生成器实例，只初始化一次，避免重复数字
    private readonly Random _random = new Random();
    
    // 战斗结果：true 表示胜利，false 表示失败
    private bool result;
    
    
    /// <summary>
    /// Boss 属性类。
    /// </summary>
    public class Boss
    {
        // Boss 坐标
        public int X;
        public int Y;
        public int MinAttack;
        public int MaxAttack;
        public int Hp;
        public bool IsDead;
        public string Icon;
        
        /// <summary>
        /// Boss 构造函数。
        /// </summary>
        public Boss()
        {
            X = 10;
            Y = 10;
            MinAttack = 1;
            MaxAttack = 10;
            // 设置初始 HP，保留为四位数以测试显示对齐
            Hp = 1500; 
            Icon = "🐙"; 
            IsDead = false;
        }

        /// <summary>
        /// 绘制 Boss 图标。
        /// </summary>
        public void Draw()
        {
            if (Hp > 0)
            {
                Console.SetCursorPosition(X, Y);
                Console.Write(Icon);
            }
        }
        
        /// <summary>
        /// 清除 Boss 在地图上的图标，并设置死亡状态。
        /// </summary>
        public void ClearIcon()
        {
            // 擦除 boss
            Console.SetCursorPosition(X, Y);
            Console.Write("  "); 
            IsDead = true;
        }
    }
    
    /// <summary>
    /// 玩家属性类。
    /// </summary>
    public class Player
    {
        // 玩家坐标
        public int X;
        public int Y;
        public int MinAttack;
        public int MaxAttack;
        public int Hp;
        // 是否处于战斗状态
        public bool IsFighting; 
        public string Icon;
        
        /// <summary>
        /// 玩家构造函数。
        /// </summary>
        public Player()
        {
            X = 2; // 初始位置 X
            Y = 1; // 初始位置 Y
            MinAttack = 1;
            MaxAttack = 10;
            // 设置初始 HP
            Hp = 1500; 
            Icon = "🎾"; 
            IsFighting = false;
        }
        
        /// <summary>
        /// 绘制玩家图标。
        /// </summary>
        public void Draw()
        {
            Console.SetCursorPosition(X, Y);
            Console.Write(Icon);
        }
        
        /// <summary>
        /// 处理玩家移动和交互逻辑。
        /// </summary>
        /// <param name="key">玩家输入按键。</param>
        /// <param name="boss">Boss 对象。</param>
        /// <param name="lady">Lady 对象。</param>
        /// <returns>0: 无动作, 1: 进入战斗, 2: 拯救公主并结束游戏。</returns>
        public int Move(char key, Boss boss, Lady lady)
        {
            // 如果正在战斗，忽略移动指令
            if (IsFighting) return 0;

            // 擦除旧位置的图标
            Console.SetCursorPosition(X, Y);
            Console.Write("  "); 
            
            int newX = X;
            int newY = Y;
            
            // 玩家图标占两个字符宽度
            const int HorizontalStep = 2;

            switch (char.ToLower(key)) // 统一转换为小写处理
            {
                case 'w': newY = Y - 1; break;
                case 's': newY = Y + 1; break;
                case 'a': newX = X - HorizontalStep; break;
                case 'd': newX = X + HorizontalStep; break;
                case ' ':
                    // 1. 检查是否触发战斗 (Boss 活着且相邻)
                    if (!boss.IsDead && 
                        ((Math.Abs(X - boss.X) <= HorizontalStep && Y == boss.Y) || (X == boss.X && Math.Abs(Y - boss.Y) == 1)))
                    {
                        IsFighting = true;
                        return 1; // 进入战斗
                    }
                    
                    // 2. 检查是否拯救公主 (Boss 已死且与 Lady 相邻)
                    if (boss.IsDead && 
                        ((Math.Abs(X - lady.X) <= HorizontalStep && Y == lady.Y) || (X == lady.X && Math.Abs(Y - lady.Y) == 1)))
                    {
                        lady.Finish();
                        return 2; // 拯救公主并结束游戏
                    }
                    return 0; 
            }

            // --- 边界检测 ---
            // 边界：X 轴从 1 到 Width-3 (因为图标占 2 个字符)
            if (newX < 1) newX = 1;
            if (newX > Width - 3) newX = Width - 3; 
            // 边界：Y 轴从 1 到 19 (地图边界是 Y=20)
            if (newY < 1) newY = 1;
            if (newY > 19) newY = 19; 

            // --- 碰撞检测 ---
            // 阻止移动到 Boss (如果活着)
            if (!boss.IsDead && newX == boss.X && newY == boss.Y)
            {
                newX = X; newY = Y;
            }
            // 阻止移动到 Lady (如果 Boss 已死)
            if (boss.IsDead && newX == lady.X && newY == lady.Y)
            {
                 newX = X; newY = Y;
            }

            // 更新玩家坐标
            X = newX;
            Y = newY;
            
            // 绘制玩家在新位置的图标
            Draw(); 
            
            return 0;
        }
    }
    
    /// <summary>
    /// 公主属性类。
    /// </summary>
    public class Lady
    {
        // 公主坐标
        public int X = 30; 
        public int Y = 10;
        // 公主图标
        public string Icon = "👸"; 
        
        /// <summary>
        /// 绘制公主图标。
        /// </summary>
        public void Draw()
        {
            Console.SetCursorPosition(X, Y);
            Console.Write(Icon);
        }

        /// <summary>
        /// 游戏胜利后的对话和结束提示。
        /// </summary>
        public void Finish()
        {
            // 游戏结束，显示对话
            Console.SetCursorPosition(3, 23);
            Console.Write("👸 谢谢你，勇者，我们在一起吧！                                          "); 
            Console.SetCursorPosition(3, 25);
            Console.Write("🌟 恭喜你，本次游戏得分为 123 分！                                      ");
            Console.SetCursorPosition(3, 27);
            Console.Write("按任意键进入结算画面...                                                 ");
            Console.ReadKey(true);
        }
    }

    /// <summary>
    /// 清除消息区域（地图下方的提示和战斗信息区域）。
    /// </summary>
    private void ClearMessageArea()
    {
        Console.SetCursorPosition(3, 23);
        Console.Write(new string(' ', Width - 6));
        Console.SetCursorPosition(3, 25);
        Console.Write(new string(' ', Width - 6));
        Console.SetCursorPosition(3, 27);
        Console.Write(new string(' ', Width - 6));
    }
    
    /// <summary>
    /// 游戏初始化设置。
    /// </summary>
    public void Init()
    {
        // 控制台基本配置
        Console.CursorVisible = false;
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Clear();
        Console.Title = "勇者斗恶龙";
        
        // 设置窗口和缓冲区大小
        try
        {
            // Height=40 包含地图(0-20)和消息/状态区域
            Console.SetWindowSize(Width, Height); 
            Console.SetBufferSize(Width, Height); 
        }
        catch (PlatformNotSupportedException)
        {
            // 平台不支持设置窗口大小，忽略此错误
        }
    }

    /// <summary>
    /// 绘制游戏边界墙壁和地图分隔线。
    /// </summary>
    private void DrawWall()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        
        // 绘制上下边界 (Y=0, Y=Height-1)
        for (int i = 0; i < Width; i++)
        {
            Console.SetCursorPosition(i, 0);
            Console.Write("■");
            Console.SetCursorPosition(i, Height - 1);
            Console.Write("■");
        }
        
        // 绘制左右边界 (X=0, X=Width-1)
        for (int i = 0; i < Height; i++)
        {
            Console.SetCursorPosition(0, i);
            Console.Write("■");
            Console.SetCursorPosition(Width - 1, i);
            Console.Write("■");
        }
        
        // 绘制地图分隔线 (Y=20)
        for (int i = 0; i < Width; i++)
        {
            Console.SetCursorPosition(i, 20);
            Console.Write("═"); 
        }
        
        Console.ForegroundColor = ConsoleColor.White; // 重置颜色
    }
    
    /// <summary>
    /// 显示标题界面并处理用户输入。
    /// </summary>
    /// <returns>返回下一个场景的 ID：2（开始游戏）或退出程序。</returns>
    private int ShowTitleScreen()
    {
        Console.Clear();
        
        // 计算菜单居中位置
        int menuX = Width / 2 - 5; 
        int menuY = Height / 7;
        
        Console.SetCursorPosition(menuX, menuY);
        Console.Write("--- 勇者斗恶龙 ---");
        
        int nowIdx = 0;
        while (true)
        {
            // 绘制菜单项，当前选中项高亮
            Console.SetCursorPosition(menuX + 3, menuY + 2);
            Console.ForegroundColor = nowIdx == 0 ? ConsoleColor.Red : ConsoleColor.White;
            Console.Write("开始游戏");
            
            Console.SetCursorPosition(menuX + 3, menuY + 4);
            Console.ForegroundColor = nowIdx == 1 ? ConsoleColor.Red : ConsoleColor.White;
            Console.Write("退出游戏");
            
            // 处理玩家输入
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            
            switch (keyInfo.KeyChar)
            {
                case 'w':
                case 'W':
                    nowIdx = (nowIdx - 1 + 2) % 2; // 向上循环
                    break;
                case 's':
                case 'S':
                    nowIdx = (nowIdx + 1) % 2; // 向下循环
                    break;
                // 玩家按下空格键或回车键确认
                case ' ':
                case '\r': 
                    switch (nowIdx)
                    {
                        case 0:
                            return 2; // 开始游戏
                        case 1:
                            Environment.Exit(0); // 退出游戏
                            break;
                    }
                    break;
            }
        }
    }

    /// <summary>
    /// 处理玩家与 Boss 的战斗逻辑。
    /// </summary>
    /// <param name="player">玩家对象。</param>
    /// <param name="boss">Boss 对象。</param>
    /// <returns>返回战斗结果：true 表示玩家胜利，false 表示玩家失败。</returns>
    private bool Fight(Player player, Boss boss)
    {
        ClearMessageArea();
        Console.SetCursorPosition(3, 23);
        Console.WriteLine("⚔️ 你和 Boss 发生了战斗！按【空格键】开始战斗回合。");
        
        while (true)
        {
            // --- 在状态区域显示当前状态 (Y=21) ---
            Console.SetCursorPosition(3, 21);
            // 使用 PadRight 确保固定宽度，防止闪烁/对齐错误
            Console.Write($"你的 HP: {player.Hp.ToString().PadRight(6)}"); 
            Console.SetCursorPosition(20, 21);
            Console.Write($"Boss HP: {boss.Hp.ToString().PadRight(6)}");
            
            char key = Console.ReadKey(true).KeyChar;
            
            if (key == ' ')
            {
                ClearMessageArea();
                
                // ================== 玩家回合 ==================
                // 攻击力随机数生成
                int playerDamage = _random.Next(player.MinAttack, player.MaxAttack + 1);
                
                boss.Hp -= playerDamage; 
                
                Console.SetCursorPosition(3, 25);
                Console.WriteLine($"你发动攻击，Boss 受到 {playerDamage} 点伤害！");

                if (boss.Hp <= 0)
                {
                    boss.Hp = 0; 
                    Console.SetCursorPosition(3, 27);
                    Console.WriteLine("🎉 Boss 已被击败！按任意键继续...");
                    Console.ReadKey(true);
                    return true;
                }

                // ================== Boss 回合 (Boss 存活才反击) ==================
                // 攻击力随机数生成
                int bossDamage = _random.Next(boss.MinAttack, boss.MaxAttack + 1);
                
                player.Hp -= bossDamage; 
                
                Console.SetCursorPosition(3, 23); // 使用 Y=23 显示最新消息
                Console.WriteLine($"Boss 反击，你受到 {bossDamage} 点伤害！");
                
                if (player.Hp <= 0)
                {
                    player.Hp = 0; 
                    Console.SetCursorPosition(3, 27);
                    Console.WriteLine("💀 你已被击败... 按任意键进入结算画面。");
                    Console.ReadKey(true);
                    return false;
                }
            }
        }
    }
    
    /// <summary>
    /// 游戏主循环。
    /// </summary>
    public void Start()
    {
        // 初始化
        Init();
        int nowSceneId = 1; // 从标题界面开始
        
        while (true)
        {
            switch (nowSceneId)
            {
                // 场景 1: 标题界面
                case 1:
                    nowSceneId = ShowTitleScreen();
                    break;
                
                // 场景 2: 游戏界面
                case 2:
                    Console.Clear();
                    // 每局游戏都创建新的 Boss, Player 和 Lady 实例
                    Boss boss = new Boss();
                    Player player = new Player();
                    Lady lady = new Lady();
                    
                    while (true)
                    {
                        DrawWall();
                        
                        // 根据 Boss 状态绘制 Boss 或 Lady
                        if (!boss.IsDead)
                        {
                            boss.Draw();
                        }
                        else
                        {
                            lady.Draw();
                        }
                        player.Draw();
                        
                        // 处理玩家输入
                        char key = Console.ReadKey(true).KeyChar;
                        int moveResult = player.Move(key, boss, lady);

                        // 检查是否触发拯救公主 (结束游戏)
                        if (moveResult == 2)
                        {
                            nowSceneId = 3;
                            result = true; // 拯救公主意味着胜利
                            break; 
                        }
                        
                        // 检查是否触发战斗或正在战斗
                        if (moveResult == 1 || player.IsFighting)
                        {
                            // 开始/继续战斗
                            result = Fight(player, boss);
                            
                            if (!result)
                            {
                                // 玩家输掉了战斗 (HP <= 0)
                                nowSceneId = 3;
                                break; 
                            }
                            
                            // 玩家赢得了战斗 (Boss HP <= 0)
                            boss.ClearIcon();
                            player.IsFighting = false;
                            
                            ClearMessageArea();
                            Console.SetCursorPosition(3, 23);
                            Console.WriteLine("🎉 你已经战胜了恶龙！快去拯救公主吧 👸"); 
                        }
                        
                        // 如果玩家在战斗后死亡，则进入结束画面
                        if (player.Hp <= 0)
                        {
                            nowSceneId = 3;
                            break;
                        }
                    } 
                    break;
                
                // 场景 3: 结束界面
                case 3:
                    ClearMessageArea();
                    
                    int endX = Width / 2 - 8;
                    int endY = Height / 7;
                    
                    while (true)
                    {
                        Console.Clear();
                        
                        Console.SetCursorPosition(endX, endY);
                        Console.ForegroundColor = result ? ConsoleColor.Green : ConsoleColor.Red;
                        Console.WriteLine("--- 勇者斗恶龙 ---");
                        
                        Console.SetCursorPosition(endX, endY + 2);
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"游戏结束，你{(result ? "赢" : "输")}了！");
                        
                        Console.SetCursorPosition(endX, endY + 4);
                        Console.WriteLine("按下【空格键】重新开始");
                        
                        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                        
                        if (keyInfo.KeyChar == ' ')
                        {
                            nowSceneId = 1; // 返回标题界面
                            break;
                        }
                    }
                    break;
            }
        }
    }
}