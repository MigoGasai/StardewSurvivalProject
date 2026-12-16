#!/usr/bin/env bash
# Compila o mod num Codespace (ou qualquer Linux com .NET 6+ e gh).
# Antes: coloque estes arquivos do jogo em ~/game  (NAO faca commit deles):
#   "Stardew Valley.dll"  StardewValley.GameData.dll  xTile.dll  BmFont.dll  Lidgren.Network.dll
set -euo pipefail
GAME="$HOME/game"
ROOT="$(cd "$(dirname "$0")" && pwd)"
[ -f "$GAME/Stardew Valley.dll" ] || { echo "Faltam as DLLs do jogo em $GAME"; exit 1; }

echo "== SMAPI (StardewModdingAPI.dll, 0Harmony.dll)"
mkdir -p "$HOME/smapi" && cd "$HOME/smapi"
if [ ! -f "$GAME/0Harmony.dll" ]; then
  gh release download -R Pathoschild/SMAPI -p '*installer.zip' --clobber
  unzip -q -o ./*installer.zip
  unzip -q -o "$(find . -path '*linux/install.dat' | head -1)" -d out
  cp out/*.dll out/smapi-internal/*.dll "$GAME/"
fi

echo "== MonoGame (NuGet)"
if [ ! -f "$GAME/MonoGame.Framework.dll" ]; then
  rm -rf "$HOME/mg" && mkdir -p "$HOME/mg" && cd "$HOME/mg"
  dotnet new classlib -n mg
  cd mg
  dotnet add package MonoGame.Framework.DesktopGL --version 3.8.2.1105
  dotnet restore
  MG="$(find "$HOME/.nuget/packages/monogame.framework.desktopgl/3.8.2.1105" -iname MonoGame.Framework.dll 2>/dev/null | head -1 || true)"
  echo "MonoGame encontrado em: ${MG:-nada}"
  if [ -z "$MG" ]; then
    echo "ERRO: MonoGame.Framework.dll nao encontrado. Conteudo do pacote:"
    find "$HOME/.nuget/packages/monogame.framework.desktopgl" -name '*.dll' 2>&1 | head -20
    exit 1
  fi
  cp "$MG" "$GAME/"
fi

echo "== Compilando o mod"
cd "$ROOT/StardewSurvivalProject"
rm -rf obj bin
dotnet restore -p:TargetFramework=net8.0 -p:GamePath="$GAME"
dotnet build --no-restore -c Release -p:TargetFramework=net8.0 -p:GamePath="$GAME" -p:EnableModDeploy=false -p:EnableModZip=true
echo; echo "Pronto. Procure o .zip em:"; find "$ROOT/StardewSurvivalProject/bin" -name '*.zip'
