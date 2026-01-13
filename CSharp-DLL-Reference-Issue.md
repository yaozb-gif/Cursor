# Cursor C# 工程无法引用 DLL 库问题

## 问题描述

在 Cursor IDE 中使用 C# 项目时，可能会遇到无法正确引用 DLL 库的问题。常见症状包括：

- IntelliSense 无法识别引用的 DLL 中的类型
- 代码编辑器显示红色错误波浪线，但实际编译成功
- 添加 DLL 引用后，IDE 无法找到命名空间
- OmniSharp 或 C# Dev Kit 无法加载项目引用

## 原因分析

此问题通常由以下原因导致：

1. **C# 扩展配置问题**：OmniSharp 或 C# Dev Kit 未正确配置
2. **项目文件格式**：使用旧式 `.csproj` 格式可能导致兼容性问题
3. **DLL 路径问题**：相对路径或绝对路径配置不正确
4. **.NET SDK 版本**：IDE 使用的 SDK 版本与项目不匹配
5. **工作区缓存**：OmniSharp 缓存未及时更新

## 解决方案

### 方案 1：重启 OmniSharp 服务器

1. 按 `Ctrl+Shift+P` 打开命令面板
2. 输入并执行 `OmniSharp: Restart OmniSharp`
3. 等待 OmniSharp 重新加载项目

### 方案 2：检查 .csproj 文件中的 DLL 引用

确保 `.csproj` 文件中的 DLL 引用格式正确：

```xml
<!-- SDK 风格项目 (推荐) -->
<ItemGroup>
  <Reference Include="YourLibrary">
    <HintPath>path\to\YourLibrary.dll</HintPath>
  </Reference>
</ItemGroup>

<!-- 或者使用 PackageReference (NuGet 包) -->
<ItemGroup>
  <PackageReference Include="YourPackage" Version="1.0.0" />
</ItemGroup>
```

### 方案 3：使用绝对路径或正确的相对路径

```xml
<ItemGroup>
  <Reference Include="MyLibrary">
    <!-- 使用项目相对路径 -->
    <HintPath>$(ProjectDir)libs\MyLibrary.dll</HintPath>
  </Reference>
</ItemGroup>
```

### 方案 4：检查 Cursor 的 C# 扩展设置

在 `settings.json` 中添加或修改以下配置：

```json
{
  "omnisharp.enableRoslynAnalyzers": true,
  "omnisharp.enableEditorConfigSupport": true,
  "omnisharp.enableImportCompletion": true,
  "omnisharp.organizeImportsOnFormat": true,
  "omnisharp.useModernNet": true,
  "dotnet.server.useOmnisharp": false
}
```

### 方案 5：清除 OmniSharp 缓存

1. 关闭 Cursor
2. 删除以下缓存文件夹：
   - Windows: `%USERPROFILE%\.omnisharp`
   - macOS/Linux: `~/.omnisharp`
3. 重新打开 Cursor 和项目

### 方案 6：使用 C# Dev Kit 替代 OmniSharp

1. 安装 Microsoft C# Dev Kit 扩展
2. 在设置中确保使用新的语言服务器：

```json
{
  "dotnet.server.useOmnisharp": false
}
```

### 方案 7：手动恢复 NuGet 包

在终端中运行：

```bash
dotnet restore
dotnet build
```

### 方案 8：检查目标框架兼容性

确保 DLL 的目标框架与项目兼容：

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <!-- 或者多目标框架 -->
    <TargetFrameworks>net6.0;net7.0;net8.0</TargetFrameworks>
  </PropertyGroup>
</Project>
```

## 示例项目结构

```
MyProject/
├── MyProject.csproj
├── Program.cs
└── libs/
    ├── ExternalLib1.dll
    └── ExternalLib2.dll
```

对应的 `.csproj` 文件：

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <Reference Include="ExternalLib1">
      <HintPath>libs\ExternalLib1.dll</HintPath>
    </Reference>
    <Reference Include="ExternalLib2">
      <HintPath>libs\ExternalLib2.dll</HintPath>
    </Reference>
  </ItemGroup>

</Project>
```

## 常见问题排查

### Q: DLL 引用正确但 IntelliSense 仍然报错？

A: 尝试以下步骤：
1. 检查 DLL 是否为托管程序集（非原生 DLL）
2. 确认 DLL 的目标框架版本
3. 重启 OmniSharp 或整个 Cursor

### Q: 编译成功但编辑器显示错误？

A: 这通常是 OmniSharp 缓存问题：
1. 执行 `OmniSharp: Restart OmniSharp`
2. 如果问题持续，清除 `.omnisharp` 缓存目录

### Q: 如何引用原生 DLL（非托管代码）？

A: 使用 P/Invoke 或 NativeLibrary：

```csharp
using System.Runtime.InteropServices;

public class NativeLib
{
    [DllImport("native.dll")]
    public static extern int NativeMethod(int param);
}
```

## 相关资源

- [Cursor 官方文档](https://cursor.sh/docs)
- [OmniSharp GitHub](https://github.com/OmniSharp/omnisharp-roslyn)
- [C# Dev Kit 文档](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit)
- [.NET SDK 下载](https://dotnet.microsoft.com/download)

## 反馈

如果以上解决方案都无法解决您的问题，请在 [Cursor Forum](https://forum.cursor.sh) 或 GitHub Issues 中提交详细的问题报告，包括：

1. Cursor 版本号
2. 操作系统版本
3. .NET SDK 版本
4. 完整的错误信息
5. 最小复现步骤
