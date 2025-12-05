using Basic._00.HelloWorld;
using Basic._01.BasicGrammar;

namespace Basic
{
  internal static class Program
  {
      private static void Main()
      {
          // Grammar.ConsoleIo();
          // Grammar.ControlFlow();
          // Grammar.Exception();
          // Grammar.Operator();
          // ConsoleGame game = new ConsoleGame();
          // game.Start();
          ConsoleGameAI game = new ConsoleGameAI();
          game.Start();
      }
  }
  
}

