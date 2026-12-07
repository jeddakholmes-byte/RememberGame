**English** · [简体中文](DEPLOY.zh-CN.md)

# Build and publish

GitHub Pages deploys the site from the `main` branch through the `Deploy Remember Me web` workflow. [Play v77](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v77.html)

## Current house playtest

The editable project is in `RememberMeUnity/`. The deployed entry is `house-review/game/v77.html`, with its payload in `house-review/game/Build/v77/`. The root and web copies of `release.json` record the current entry and source revision.

The review player uses default gzip compression. After exporting WebGL, run `python tools/pack-web-playtest.py <Unity-output> <Pages-staging> v77`. The script splits the data file into GitHub-compatible parts and checks that they reproduce the original bytes.

## Build

Install Unity 6000.6.1f1 with Web Build Support. In Unity, choose Remember Me → Build for GitHub Pages. The output is RememberMeUnity/Build/GitHubPages/docs/ and includes both acts and the font license.

For command-line builds, run the following from the repository root after replacing the Editor path.

~~~powershell
$unityEditor = 'C:/Path/To/Unity/Editor/Unity.exe'
$projectPath = (Resolve-Path RememberMeUnity).Path
$outputPath = Join-Path $projectPath 'Build/GitHubPages/docs'
$logPath = Join-Path $projectPath 'Build/Review/WebBuild.log'
New-Item -ItemType Directory -Path (Split-Path $logPath) -Force | Out-Null
& $unityEditor -batchmode -nographics -quit -projectPath $projectPath -buildTarget WebGL -executeMethod RememberMe.Editor.BakeryBuild64.Web -customBuildPath $outputPath -logFile $logPath
~~~

Check the exit code and REMEMBER_CLEAN_WEB_BUILD_PASS in the log. Building regenerates the Act I scene.

For Windows, use the same Editor and project with `-buildTarget StandaloneWindows64` and `-executeMethod RememberMe.Editor.BakeryBuild64.Windows`. The default output is `Build/Windows/RememberMe.exe`.

## Verify

From RememberMeUnity/, install Node.js and prepare the browser test dependencies.

~~~sh
npm install --prefix QA --no-save --package-lock=false playwright
npx --prefix QA playwright install chromium
node QA/Verify-Web.cjs
~~~

REMEMBER_PLAYWRIGHT can point to an existing Playwright module. REMEMBER_BROWSER can specify a Chrome or Chromium executable. The script tests Build/GitHubPages/docs/, writes captures to Build/Review/Web/ and reports REMEMBER_WEB_VERIFIED when complete.

Coverage includes WASD menu navigation, both acts, recipe undo, scripted walking frames and browser save persistence. Also play the specific route affected by your change.

## Publish

1. Complete source changes and verification on a task branch.
2. Copy the staged `Build/<version>/` and font license into `house-review/game/`. Save the staged `index.html` there as `<version>.html`.
3. Update both release manifests, README links and historical redirects. Keep the current web payload on `main` and publish versioned downloads through GitHub Releases.
4. Run `node tools/check-repo.cjs` and `node tools/check-archive-links.cjs`, then merge the release pull request into `main`.
5. Check the matching Pages deployment. Open the public page and verify the game loads, the play button and keyboard work, and the feedback link names the current version.

Existing version directories serve shared URLs. Check references and shared links before reorganizing those directories.

## Historical material

The original RPG Maker MV project is game/Game.rpgproject, with a browser player in game/. [Earlier Actions and GameCI deployment samples](../RememberMeUnity/Docs/Archive/LegacyDeployment/) are archived for reference.
