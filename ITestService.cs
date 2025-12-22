using System;
using MagicOnion;

namespace PjOutGame.Shared
{
    public interface ITestService : IService<ITestService>
    {
        // 数値を2倍にするテストAPI
        UnaryResult<int> DoubleNumber(int number);

        // 文字列を逆順にするテストAPI
        UnaryResult<string> ReverseString(string input);

        // 2つの数値を足し算するテストAPI
        UnaryResult<int> AddNumbers(int a, int b);

        // 現在時刻を取得するテストAPI
        UnaryResult<DateTime> GetCurrentTime();
    }
}

