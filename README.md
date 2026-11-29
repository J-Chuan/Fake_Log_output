# FakeLogOutput

一个用于生成模拟日志的 .NET 控制台程序。每次运行都会创建一个新的日志文件，并随机生成指定行数的测试日志。

## 环境要求

- .NET SDK 10.0 或更高版本

## 运行方法

在项目根目录执行：

```bash
dotnet run --project FakeLogOutput
```

程序启动后会提示输入日志行数，例如：

```text
LogOutput Path:C:\YourProject\output_log
log line:
```

输入一个非负整数并回车，例如 `100`，程序会生成 100 条模拟日志。

## 输出文件

日志默认保存在当前运行目录的 `output_log` 文件夹中。

- 第一次运行：生成 `output.log`
- 第二次运行：生成 `output_2.log`
- 第三次运行：生成 `output_3.log`
- 后续运行：编号继续递增

程序会扫描已有文件中的最大编号，每次运行都创建新文件，不覆盖或追加到旧文件。文件使用 UTF-8 编码。

每个文件首先写入一行程序说明，然后写入指定数量的模拟日志。例如输入 `3` 后，文件共包含 4 行：

```text
#2026-11-30 14:39:43 from:FakeLogOutput, no real meaning.
2026-11-30 14:39:43|INFO|/api/v1/login|200|45|192.168.1.15
2026-11-30 14:39:43|WARNING|/api/v1/register|400|120|192.168.1.200
2026-11-30 14:39:43|ERROR|/api/v1/blog|500|300|192.168.1.66
```

## 日志格式

```text
时间|级别|接口路径|状态码|延迟|IP 地址
```

各字段的生成规则：

- 时间：`yyyy-MM-dd HH:mm:ss`
- 级别：随机生成 `INFO`、`WARNING` 或 `ERROR`
- 接口路径：随机生成 `/api/v1/login`、`/api/v1/register` 或 `/api/v1/blog`
- 状态码：`INFO` 对应 `100`、`200` 或 `300`，`WARNING` 对应 `400`，`ERROR` 对应 `500`
- 延迟：6 到 500 之间的随机整数
- IP 地址：`192.168.1.0` 到 `192.168.1.255` 之间的随机地址

## 编译运行

也可以先编译，再直接运行生成的可执行文件：

```bash
dotnet build FakeLogOutput.slnx
dotnet FakeLogOutput/bin/Debug/net10.0/FakeLogOutput.dll
```

直接运行 DLL 时，`output_log` 文件夹会创建在命令执行时所在的目录。
