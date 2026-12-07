#!/usr/bin/env bash
# ShimmerItemReplace 1.4.5.8 构建脚本
# 用法: ./build.sh <TShock服务器目录> [ref-libs目录]
#   参数1: TShock 6.2.1 服务端根目录（需要其 ServerPlugins/MonoMod.RuntimeDetour.dll）
#   参数2: 存放 TShockAPI.dll、TerrariaServer.dll、OTAPI.dll、Newtonsoft.Json.dll 的目录
#          省略时默认用 <服务端>/bin
set -euo pipefail

if [ $# -lt 1 ]; then
  echo "用法: $0 <TShock服务器目录> [ref-libs目录]"
  exit 1
fi

SERVER="$(cd "$1" && pwd)"
LIBS="$SERVER/bin"
if [ $# -ge 2 ]; then
  LIBS="$(cd "$2" && pwd)"
fi

PLUGINS="$SERVER/ServerPlugins"
HERE="$(cd "$(dirname "$0")" && pwd)"

echo "TShock 服务端: $SERVER"
echo "引用库目录  : $LIBS"

dotnet build "$HERE/src/ShimmerItemReplacePlugin/ShimmerItemReplace.csproj" \
  -c Release \
  -p:TShockLibs="$LIBS" \
  -p:ServerPluginsDir="$PLUGINS" \
  -o "$HERE/dist"

echo
echo "构建完成：$HERE/dist/ShimmerItemReplace.dll"
echo "已自动部署到: $PLUGINS"
