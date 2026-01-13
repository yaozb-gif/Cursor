// Cursor C# DLL 引用示例
// 此示例演示如何在 Cursor 中正确配置 DLL 引用

using System;
using Newtonsoft.Json;

namespace CSharpDllDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Cursor C# DLL 引用示例 ===");
            Console.WriteLine();

            // 示例：使用 Newtonsoft.Json (NuGet 包)
            var obj = new { Name = "测试", Value = 123 };
            string json = JsonConvert.SerializeObject(obj, Formatting.Indented);
            Console.WriteLine("JSON 序列化示例:");
            Console.WriteLine(json);
            Console.WriteLine();

            // 如果您有自定义 DLL，可以这样使用：
            // using ExampleLibrary;
            // var result = ExampleClass.SomeMethod();

            Console.WriteLine("如果 IntelliSense 无法识别引用的 DLL：");
            Console.WriteLine("1. 按 Ctrl+Shift+P 运行 'OmniSharp: Restart OmniSharp'");
            Console.WriteLine("2. 检查 .csproj 文件中的 HintPath 是否正确");
            Console.WriteLine("3. 确保 DLL 的目标框架与项目兼容");
        }
    }
}
