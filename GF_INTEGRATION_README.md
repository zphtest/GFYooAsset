# Game Framework 集成说明

## 集成概述

本项目已成功集成 Game Framework (GF) 源码，采用源码集成方式（不使用 DLL）。

### 项目信息
- **Unity 版本**: 2022.3.62f2
- **Game Framework 版本**: Master 分支（最新稳定版）
- **集成方式**: 源码集成

## 目录结构

```
Assets/
├── GameFramework/              # GF 框架核心（纯 C# 库）
│   ├── Runtime/                # 运行时源码
│   │   ├── Assembly-CSharp-firstpass.asmdef
│   │   ├── Base/
│   │   ├── Config/
│   │   ├── DataNode/
│   │   ├── DataTable/
│   │   └── ...其他模块
│   └── Editor/                 # 编辑器源码
│       └── Assembly-CSharp-firstpass.Editor.asmdef
├── UnityGameFramework/         # UGF Unity 集成层
│   ├── Runtime/                # 运行时代码
│   │   ├── UnityGameFramework.Runtime.asmdef
│   │   ├── Base/
│   │   ├── Entity/
│   │   └── ...其他模块
│   └── Editor/                 # 编辑器代码
│       └── UnityGameFramework.Editor.asmdef
├── GameFrameworkScripts/       # 游戏业务脚本目录
│   ├── GameFrameworkScripts.asmdef
│   └── Scripts/
│       └── GFTest.cs           # 集成测试脚本
├── Resources/                  # 资源目录
│   └── GameFramework/
│       └── Config/             # 配置文件目录
├── StreamingAssets/            # 流式资源目录
│   └── AssetBundles/           # AssetBundle 输出目录
└── Scenes/                     # 场景目录
    └── SampleScene.unity
```

## 程序集依赖关系

```
Assembly-CSharp-firstpass (GF 核心)
    ↓
Assembly-CSharp-firstpass.Editor (GF 编辑器)
    ↓
UnityGameFramework.Runtime (UGF 运行时)
    ↓
UnityGameFramework.Editor (UGF 编辑器)
    ↓
GameFrameworkScripts (游戏业务代码)
```

## 快速开始

### 1. 初始化框架

在 Unity 编辑器中：

1. 打开场景 `Assets/Scenes/SampleScene.unity`
2. 在 Hierarchy 窗口中创建一个空的 GameObject，命名为 "GameFramework"
3. 添加组件：Add Component → Game Framework → Base
4. （可选）添加其他需要的组件，如：
   - Game Framework → Data Node
   - Game Framework → Entity
   - Game Framework → Event
   - 等等

### 2. 测试集成

1. 将 `Assets/GameFrameworkScripts/Scripts/GFTest.cs` 脚本添加到场景中的 GameObject
2. 运行场景
3. 查看 Console 窗口，应该看到类似以下的输出：
   ```
   Game Framework 日志系统测试
   GF初始化状态: True
   BaseComponent 获取成功，Game Framework 已正确集成！
   ```

### 3. 开始游戏开发

在 `Assets/GameFrameworkScripts/Scripts/` 目录下创建你的游戏脚本，引用 `UnityGameFramework.Runtime` 命名空间即可使用 GF 框架的所有功能。

## 主要功能模块

Game Framework 提供以下核心模块：

- **Base**: 框架基础组件
- **Config**: 配置管理
- **DataNode**: 数据节点管理
- **DataTable**: 数据表管理
- **Debugger**: 调试器
- **Download**: 下载管理
- **Entity**: 实体管理
- **Event**: 事件管理
- **FileSystem**: 文件系统管理
- **Fsm**: 有限状态机
- **Localization**: 本地化
- **Network**: 网络管理
- **ObjectPool**: 对象池
- **Procedure**: 流程控制
- **Resource**: 资源管理
- **Scene**: 场景管理
- **Setting**: 设置管理
- **Sound**: 音频管理
- **UI**: UI 管理
- **WebRequest**: Web 请求
- **Utility**: 工具类

## 注意事项

1. **程序集定义**: 不要随意修改 `.asmdef` 文件，确保依赖关系正确
2. **配置文件**: 框架配置文件应放在 `Assets/Resources/GameFramework/Config/` 目录下
3. **AssetBundle**: 使用 AssetBundle 时，资源应放在 `Assets/StreamingAssets/AssetBundles/` 目录
4. **TextMeshPro**: 项目已包含 TextMeshPro 3.0.7，UGF 依赖此包

## 常见问题

### Q: 编译错误 "找不到类型或命名空间"
A: 确保：
1. 所有 `.asmdef` 文件都已正确配置
2. Unity 编辑器已完成资源导入
3. 没有编译错误在 Console 窗口

### Q: BaseComponent 获取失败
A: 确保：
1. 场景中已添加 BaseComponent 组件
2. BaseComponent 在其他脚本之前初始化（使用 Script Execution Order）

### Q: 如何更新 GF 框架？
A: 由于使用源码集成，可以：
1. 从 GitHub 拉取最新代码
2. 手动替换对应的源文件
3. 注意检查 API 变更

## 相关资源

- **Game Framework 官网**: https://gameframework.cn/
- **GitHub 仓库**: https://github.com/EllanJiang/GameFramework
- **在线文档**: https://gameframework.cn/docs/
- **示例项目**: https://github.com/EllanJiang/StarForce

## 版本历史

- **2026-01-29**: 初始集成，完成基础框架集成
