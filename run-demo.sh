#!/bin/sh
# 在 devbox（无显示器）上跑 NptUiKit.Demo：Xvfb 虚拟屏 + 字体别名（Segoe UI Variable → Noto Sans CJK）
set -e
cd "$(dirname "$0")"
export NPT_THEME="${NPT_THEME:-light}"
exec xvfb-run -a -s "-screen 0 1600x1000x24" dotnet samples/NptUiKit.Demo/bin/Release/net10.0/NptUiKit.Demo.dll "$@"
