# DougongUI · 斗拱 UI

**以强规范、模板与绑定组合界面的 Unity UI 框架。**

*DougongUI is a convention-first, composable UI framework for Unity.*

[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

> 本仓库是 **DougongUI Community Edition（社区版）**，采用 MIT 许可，面向学习、独立项目与团队基础使用。社区版以稳定为主，采用尽力而为的小幅维护策略，详见 [MAINTAINING.md](MAINTAINING.md)。

> 项目中文介绍 Blog：[UnityUI 框架 LowoUN-UI](https://www.loywong.com/unityui%e6%a1%86%e6%9e%b6lowoun-ui/)（写于前身 LowoUN-UI 时期，最新状态以本 README 与 [CHANGELOG.md](CHANGELOG.md) 为准）

## English Summary

**DougongUI** is a convention-first, composable UI framework for Unity based on UGUI. It combines strongly typed panel lifecycle and routing (`UIHub`, `UILinker`, `UIScene`), declarative object/event binding through `UIHolder` and custom Inspectors, `UIHandler` + `UIBinder` templates, reusable list/HUD/animation components, and text-driven panel configuration. Released under the MIT License as the **Community Edition**, it is designed for learning, indie projects, and team foundations. The full documentation is currently in Chinese; see the quick start below to run the sample scenes in Unity `2021.3.8f1`.

## 界面预览

以下截图与动图均取自本仓库 `Assets/Entry/Entry.unity` 的可运行示例（Unity `2021.3.8f1`，1280×720）：

![Samples → Components → CheckDialog → 通知 快速演示](Docs/Images/quick-tour.gif)

| Samples 面板 | Components 组件展示 |
| :---: | :---: |
| ![Samples 面板](Docs/Images/samples-panel.png) | ![Components 组件展示](Docs/Images/components-panel.png) |
| **CheckDialog 弹窗** | **HUD 通知** |
| ![CheckDialog 弹窗](Docs/Images/check-dialog.png) | ![HUD 通知](Docs/Images/notify.png) |

## 为什么叫斗拱

斗拱不是单一装饰构件，而是由标准化的斗、拱、昂等构件，按固定法式层层咬合、组合成承托整体结构的体系。

DougongUI 的设计思路与此相通：

| 斗拱 | DougongUI |
| --- | --- |
| 标准化的构件 | `UIHolder`、内置组件、Binder 与 Handler 模板 |
| 固定营造法式 | 强规范的类型映射、枚举生成、特性约束与文本配置 |
| 构件之间榫卯咬合 | 对象 ID、事件绑定，以及 Binder 与 Handler 的协作 |
| 组合形成建筑整体 | 用面板、弹窗、列表与 HUD 组合出完整界面 |

框架不试图隐藏 UI 的结构，而是让界面对象、交互事件、数据更新与加载规则都能被明确描述、检查和复用。

## 核心能力

- **面板生命周期与路由**：`UIHub`、`UILinker`、`UIScene` 管理面板实例、加载、关闭、场景切换和浏览历史。
- **模板化开发流程**：每个界面由 `UIHandler` 的 partial 类声明对象与事件，由 `UIBinder` 处理布局和数据更新，`UIHolder` 在 Inspector 中按枚举绑定对象与事件。
- **编辑器辅助**：提供 `UIHolder`、列表、HUD 文本/动作等自定义 Inspector，以及 Binder、Handler、Feature 的代码片段模板，用于生成枚举和样板代码。
- **文本化配置**：示例业务通过 `uilayerpanel.txt`、`uiscenedefault.txt` 声明面板层级与场景默认界面。
- **界面组件**：包含列表（规则、不规则、居中布局）、滚动视图、按钮、页签、滑块、输入框、分组拖拽、进度条等常用组件。
- **动画与状态**：`UIStateAnimator`、`UIEventAnimator`、`UIAnimPlayer`、`UIFrameAnimPlayer` 等提供面板状态、事件反馈与帧动画能力。
- **HUD 支持**：提供世界坐标到 UI 坐标转换，以及 HUD 文本、气泡、伤害数字、通知和动作特效组件。
- **扩展能力**：分辨率适配、3D 模型/RawImage 显示、图集与资源加载，以及 WebView 集成。

## 环境要求

- **Unity**：基线版本为 `2021.3.8f1`，由 [ProjectSettings/ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) 记录，Unity Hub 打开工程时会自动匹配该版本；其他 Unity 版本尚未经过完整验证。
- **UI 基础**：UGUI。工程使用 Unity Package Manager 中的 `com.unity.ugui`、`com.unity.textmeshpro`、`com.unity.timeline`、`com.unity.2d.sprite` 等包，具体版本见 [Packages/manifest.json](Packages/manifest.json)。

## 快速开始

1. 使用 Unity Hub 添加本工程目录，选择 Unity `2021.3.8f1` 打开。
2. 等待资源导入和脚本编译完成。
3. 打开 `Assets/Entry/Entry.unity`，点击 **Play** 运行主流程示例。
4. 组件与编辑辅助能力可查看 `Assets/Framework/Helper/UIHelper.unity`；事件广播工具可查看 `Assets/Plugins/Util/Notify/Test/demo.unity`。

```bash
git clone https://github.com/loywong/DougongUI.git
```

## 工程结构

```text
Assets/
├── Entry/                         # 示例入口场景与启动脚本
├── Business_Sample/               # 示例 UI 业务：UIHandler、Binder、配置与 Prefab
│   ├── UI/Script/                 # UIHandler.cs、UILogic.cs 及 Tmpl 模板实例
│   ├── UI/Art/                    # 示例面板 Prefab 与动画
│   └── INI/                       # 图集、层级与场景默认界面配置
├── Framework/                     # DougongUI 框架主体
│   ├── Core/                      # UIHub、UILinker、UIBinder、UIDef、UIScene 等核心
│   ├── Visual/                    # UIHolder、交互组件、列表与 HUD 组件
│   ├── Anim/                      # 动画、状态与事件反馈
│   ├── Util/                      # 资源、浏览历史、适配、事件与辅助工具
│   ├── Editor/                    # 编辑器扩展与自定义 Inspector
│   ├── Tmpl/                      # 基础对话框、加载、通知等公共模板
│   └── Helper/                    # 代码片段模板、组件示例与 UIHelper 场景
└── Plugins/                       # 基础模块、工具库与第三方集成
    ├── Module/                    # Asset、Camera 模块
    ├── Util/                      # 日志、事件、数据工具等
    └── 3rd/WebView/               # 第三方 WebView 集成（独立许可）
```

## 一次界面开发的基本流程

1. 在业务的 `UIHandler.cs` 中声明 `UIPanelType`，通过 `[UIPrefabDesc]` 关联 Prefab、面板分类以及弹窗背景类型。
2. 为具体面板编写 `UIHandler.X.cs` partial 文件，定义 `Objs_X` 与 `Evts_X` 枚举、Binder 构造函数和交互事件入口；也可以从 `Assets/Framework/Helper/CodeSnippet/` 的模板开始。
3. 编写 `UIBinderX`，在 `OnStart` 等生命周期中通过 Binder 更新文本、图片、显隐、列表等界面元素。
4. 将 `UIHolder` 挂到面板根节点，在 Inspector 里按 `Objs_X` / `Evts_X` 绑定子对象与交互事件。
5. 运行后，`UIHolder` 会向 `UILinker` 注册并由 `UIHub` 创建对应 Binder；交互事件通过 `UILinker` 转发给 `UIHandler`，关闭时依次释放列表项、子项、3D 模型和 Binder 资源。

核心命名空间统一在 `DougongUI` 下，不再保留多余的 `Module.UI` 层级：

- `DougongUI`：核心运行时与入口
- `DougongUI.Com`：交互组件与列表
- `DougongUI.HUDText` / `DougongUI.HudAction`：HUD 文本与动作
- `DougongUI.Business`：示例业务与模板命名空间
- `DougongUI.Util` / `DougongUI.Util.Notify` / `DougongUI.Util.Log`：工具与事件广播
- `DougongUI.Module.Asset` / `DougongUI.Module.Cameras`：资源与相机模块

## 社区版与维护

- 本仓库是免费的 **Community Edition**，以 MIT 许可发布；版本记录见 [CHANGELOG.md](CHANGELOG.md)，当前基线为 `v1.0.0`。
- 当前维护重点是严重缺陷、安全性问题、导入/编译阻断以及基线版本的明显兼容性问题。
- 不承诺固定发布时间、响应时限或长期支持周期；欢迎通过 GitHub Issues 提交可复现的问题。
- 外部代码贡献在合并前需要先与维护者确认贡献许可安排，详见 [MAINTAINING.md](MAINTAINING.md)。
- 未来若推出商业增强版，它将作为独立版本提供增量能力和服务；**本仓库已经开源的能力不会从社区版中收回**。

## 第三方组件与许可

- 本工程代码采用 [MIT License](LICENSE)，Copyright (c) 2021 Loy Wong。
- `Assets/Plugins/3rd/WebView/` 来自 unity-webview 项目，遵循其独立的 zlib 风格许可，Copyright (C) 2011 Keijiro Takahashi、Copyright (C) 2012 GREE, Inc.；完整声明见 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)。
- Unity Engine、UGUI、TextMeshPro 等 Unity 官方包不包含在本仓库代码中，遵循 Unity 自身条款。

历史说明：本工程早期名为 `LowoUN-UI`，自 2026 年起更名为 **DougongUI / 斗拱 UI**，以区别于 LowoUN 游戏框架中的基础 UI 模块。
