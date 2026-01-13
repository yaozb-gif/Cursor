# C# DLL 引用示例项目

此示例项目演示如何在 Cursor IDE 中正确配置 C# DLL 引用。

## 快速开始

```bash
cd examples/CSharpDllDemo
dotnet restore
dotnet build
dotnet run
```

## 项目结构

```
CSharpDllDemo/
├── .vscode/
│   └── settings.json    # Cursor/VS Code 配置
├── libs/                # 存放外部 DLL 文件
├── CSharpDllDemo.csproj # 项目文件（包含引用配置）
├── Program.cs           # 主程序
└── README.md           # 本文件
```

## 引用 DLL 的方法

### 1. 引用本地 DLL 文件

将 DLL 放入 `libs/` 文件夹，然后在 `.csproj` 中添加：

```xml
<ItemGroup>
  <Reference Include="YourLibrary">
    <HintPath>libs\YourLibrary.dll</HintPath>
  </Reference>
</ItemGroup>
```

### 2. 引用 NuGet 包

```xml
<ItemGroup>
  <PackageReference Include="PackageName" Version="1.0.0" />
</ItemGroup>
```

### 3. 引用其他项目

```xml
<ItemGroup>
  <ProjectReference Include="..\OtherProject\OtherProject.csproj" />
</ItemGroup>
```

## 故障排除

如果 IntelliSense 无法识别引用：

1. **重启语言服务器**：`Ctrl+Shift+P` → `OmniSharp: Restart OmniSharp`
2. **恢复包**：`dotnet restore`
3. **检查设置**：确保 `.vscode/settings.json` 配置正确
4. **清理重建**：`dotnet clean && dotnet build`
