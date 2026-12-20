# 更新日志

本项目的发布版本以 Git 标签和 GitHub Release 记录，版本号尽量遵循语义化版本习惯。维护策略与发布约定见 [MAINTAINING.md](MAINTAINING.md)。

## [v1.0.0] - 2026-12-21

首个 **DougongUI Community Edition** 基线版本。

### 基线信息

- Unity：`2021.3.8f1`；`ProjectSettings/ProjectVersion.txt` 已纳入版本控制，Unity Hub 打开工程时会自动匹配该版本。
- UI 基座：UGUI；示例依赖 `com.unity.ugui`、`com.unity.textmeshpro 3.0.9`、`com.unity.timeline 1.8.7`、`com.unity.test-framework 1.4.4` 等，具体见 [Packages/manifest.json](Packages/manifest.json)。
- 许可：代码采用 [MIT License](LICENSE)；`Assets/Plugins/3rd/WebView/` 遵循其独立的 zlib 风格许可，完整声明见 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)。

### 主要内容

- 面板生命周期与路由：`UIHub`、`UILinker`、`UIScene`。
- 模板化开发流程：`UIHandler` partial、`UIBinder` 与 `UIHolder` 自定义 Inspector 绑定。
- 交互组件：列表、滚动视图、按钮、页签、滑块、输入框、分组拖拽、进度条等。
- 动画与 HUD：`UIStateAnimator`、`UIEventAnimator`、HUD 文本、通知与动作特效。
- 编辑器辅助、文本化配置（`uilayerpanel.txt`、`uiscenedefault.txt`）与示例场景（`Assets/Entry/Entry.unity`、`Assets/Framework/Helper/UIHelper.unity`、`Assets/Plugins/Util/Notify/Test/demo.unity`）。
- README 提供中文说明、英文摘要与示例界面截图/动图预览。

历史说明：本工程早期名为 `LowoUN-UI`，自 2026 年起更名为 **DougongUI / 斗拱 UI**，以区别于 LowoUN 游戏框架中的基础 UI 模块。
