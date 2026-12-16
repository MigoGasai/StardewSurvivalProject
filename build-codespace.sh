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
if [ ! -f "$GAME/StardewModdingAPI.dll" ]; then
  gh release download -R Pathoschild/SMAPI -p '*installer.zip' --clobber
  unzip -q -o ./*installer.zip
  unzip -q -o "$(find . -path '*linux/install.dat' | head -1)" -d out
  cp out/*.dll "$GAME/"
fi

echo "== MonoGame (NuGet)"
if [ ! -f "$GAME/MonoGame.Framework.dll" ]; then
  mkdir -p "$HOME/mg" && cd "$HOME/mg"
  [ -d mg ] || dotnet new classlib -n mg >/dev/null
  cd mg && dotnet add package MonoGame.Framework.DesktopGL --version 3.8.2.1105 >/dev/null && dotnet build -c Release >/dev/null
  cp "$(find "$HOME/.nuget/packages/monogame.framework.desktopgl" -path '*lib/net6.0/MonoGame.Framework.dll' | head -1)" "$GAME/"
fi

echo "== Compilando o mod"
cd "$ROOT/StardewSurvivalProject"
dotnet build -c Release -p:GamePath="$GAME" -p:EnableModDeploy=false -p:EnableModZip=true
echo; echo "Pronto. Procure o .zip em:"; find "$ROOT/StardewSurvivalProject/bin" -name '*.zip'
