# SIOTExplorer 独立工程 (`siot-explorer-engineering`)

本工程从 `recovered-source/SIOTExplorer` 提取并整理为独立可编译目录，覆盖全部 **52 个 C# / WPF (.NET Framework 4.5.2, x86)** 工程及自建 `Chart/chart/*.html` 前端页面，不依赖原版只读目录 `SIOTExplorer/` 或 `recovered-source/`。

## 目录结构

| 目录 / 文件 | 说明 |
|---|---|
| `SIOTExplorer/` | 主客户端程序工程（`SIOTExplorer.exe`） |
| `Chart/`、`Chart.Line/`、`Chart.Bar/`、`Chart.LineBar/`、`Chart.Pie/`、`Chart.Dashboard/`、`Chart.Pip/`、`HMIChart/` | 图表控件与自建 `Chart/chart/*.html` 页面 |
| `SYC.*`、`Data*`、`ProtocalManagement/`、`Script/`、`ProductFlow*`、`ClientDriver/`、`SIOTDriverSdk/`、`SIOTGatewayAPI/` | 数据访问、驱动接口、脚本、控件库与核心业务 DLL |
| `third_party/` | 第三方依赖 DLL 与 `x86/CefSharp 81.3.100` 运行时 |
| `Directory.Build.targets` | 自动将 `third_party/` 与 `third_party/x86/` 纳入引用搜索路径 |
| `tools/siot_explorer_package.py` | 拓扑序 `/restore` + Release 干净构建与成品打包自检工具 |

## 干净构建与打包命令

```powershell
python .\tools\siot_explorer_package.py `
  --orig-dir .\third_party `
  --recovered-root . `
  --report-out .\out\package-report.json `
  --package-out .\out\SIOTExplorer
```
