# Third-Party Notices / 第三方组件声明

本仓库整体采用 [MIT License](LICENSE)。以下第三方组件遵循其各自许可，不适用 MIT License。

## unity-webview (WebView)

涉及目录：`Assets/Plugins/3rd/WebView/`

包含但不限于以下文件：

- `WebViewObject.cs`
- `Android/WebViewPlugin.jar`
- `iOS/WebView.mm`
- `iOS/Editor/UnityWebViewPostprocessBuild.cs`
- `WebView.bundle/`

原始版权声明：

```text
Copyright (C) 2011 Keijiro Takahashi
Copyright (C) 2012 GREE, Inc.

This software is provided 'as-is', without any express or implied
warranty.  In no event will the authors be held liable for any damages
arising from the use of this software.

Permission is granted to anyone to use this software for any purpose,
including commercial applications, and to alter it and redistribute it
freely, subject to the following restrictions:

1. The origin of this software must not be misrepresented; you must not
   claim that you wrote the original software. If you use this software
   in a product, an acknowledgment in the product documentation would be
   appreciated but is not required.
2. Altered source versions must be plainly marked as such, and must not be
   misrepresented as being the original software.
3. This notice may not be removed or altered from any source distribution.
```

说明：

- 上述组件在仓库中保留其原始版权与许可声明。
- 本项目中的 WebView 组件仅作为独立第三方集成提供，不属于 Dougong UI 核心代码，也不在 MIT License 覆盖范围内。
- 如需分发包含该组件的构建产物，请同时遵守上述许可条款。

## Unity Engine 与 Unity 官方包

本仓库不包含 Unity Engine 本体。工程通过 Unity Package Manager 引用的官方包（如 UGUI、TextMeshPro、Timeline、2D Sprite 等）不在此仓库内重新分发，其使用遵循 Unity 的相关条款与各包随附许可。

## 其他内容

当前仓库未发现独立分发的第三方字体、音频或贴图文件。如后续引入其他第三方内容，应在合并前补充到本文件并保留其原始许可声明。
