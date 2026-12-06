[English](DEPLOY.md) · **简体中文**

# 构建和发布

GitHub Pages 通过 `Deploy Remember Me web` 工作流部署 `main` 分支的站点。[在线试玩 v75](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v75.html)

## 当前家庭场景试玩

可编辑工程位于 `RememberMeUnity/`。试玩入口是 `house-review/game/v75.html`，网页资源位于 `house-review/game/Build/v75/`。根目录和网页目录中的两份 `release.json` 记录当前入口和源码提交。

审阅版使用默认 gzip 压缩。Unity 导出 WebGL 后，运行 `python tools/pack-web-playtest.py <Unity-output> <Pages-staging> v75`。脚本会按 GitHub 文件大小限制切分数据，并核对拼接后与原始文件一致。

## 构建

安装 Unity 6000.6.1f1 和 Web Build Support。在 Unity 中选择 Remember Me → Build for GitHub Pages，输出目录为 RememberMeUnity/Build/GitHubPages/docs/，包含第一、二幕及字体许可证。

命令行构建可从仓库根目录执行。将下面的编辑器路径替换为本机路径。

~~~powershell
$unityEditor = 'C:/Path/To/Unity/Editor/Unity.exe'
$projectPath = (Resolve-Path RememberMeUnity).Path
$outputPath = Join-Path $projectPath 'Build/GitHubPages/docs'
$logPath = Join-Path $projectPath 'Build/Review/WebBuild.log'
New-Item -ItemType Directory -Path (Split-Path $logPath) -Force | Out-Null
& $unityEditor -batchmode -nographics -quit -projectPath $projectPath -buildTarget WebGL -executeMethod RememberMe.Editor.BakeryBuild64.Web -customBuildPath $outputPath -logFile $logPath
~~~

检查退出码和日志中的 REMEMBER_CLEAN_WEB_BUILD_PASS。构建会重新装配第一幕场景。

Windows 构建使用同一编辑器和工程，参数为 `-buildTarget StandaloneWindows64` 和 `-executeMethod RememberMe.Editor.BakeryBuild64.Windows`，默认输出为 `Build/Windows/RememberMe.exe`。

## 验证

在 RememberMeUnity/ 目录执行浏览器验证。需要 Node.js 和 Playwright，可在 QA 目录安装本地测试依赖。

~~~sh
npm install --prefix QA --no-save --package-lock=false playwright
npx --prefix QA playwright install chromium
node QA/Verify-Web.cjs
~~~

已有 Playwright 时，可用 REMEMBER_PLAYWRIGHT 指向其模块。REMEMBER_BROWSER 可指定 Chrome／Chromium 可执行文件。脚本默认测试 Build/GitHubPages/docs/，完整通过后输出 REMEMBER_WEB_VERIFIED，截图写入 Build/Review/Web/。

脚本覆盖 WASD 菜单导航、两幕流程、卡片撤回、剧情行走帧和浏览器存档恢复。还需试玩本次变动涉及的具体位置及操作。

## 发布新版本

1. 在任务分支完成源码、素材和验证。
2. 将打包后的 `Build/<version>/` 和字体许可证放入 `house-review/game/`，将打包生成的 `index.html` 保存为该目录下的 `<version>.html`。
3. 更新两份发布清单、README 和历史跳转入口。GitHub Releases 保留各版本的下载包，`main` 提供当前网页构建。
4. 执行 `node tools/check-repo.cjs` 和 `node tools/check-archive-links.cjs`，通过 Pull Request 合并至 `main`。
5. 确认对应的 Pages 部署已成功。从公开链接检查资源加载、试玩按钮、键盘操作和反馈入口版本。

现有版本目录承载已分享的链接。需要调整历史目录时，先检查入口、引用和对应分享地址。

## 早期工程与部署样例

原 RPG Maker MV 工程在 game/，可通过本地 HTTP 服务试玩，编辑入口为 game/Game.rpgproject。Unity 的当前发布流程如上。

[历史 GitHub Actions／GameCI 样例](../RememberMeUnity/Docs/Archive/LegacyDeployment/) 保存了早期发布方案。
