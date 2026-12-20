#!/bin/bash
# The editor of the checkout this file is in, WITHOUT a window, joined to the MCP bridge (20 December 2026).
# Why: a window editor can stand on a modal dialog nobody can click ("Packages with Errors" at start), and every
# bridge call then answers success:false with nulls. Without a window there are no dialogs. The plugin joins the bridge
# in batch mode only with UNITY_MCP_ALLOW_BATCH set. Play mode, execute_code and the robot drivers work; screenshots of
# the Game view do not. A window-less editor opens an empty scene: open the start menu before Play
# (EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity")). Run it in the background; stop it by ending the task.
#   bash Docs/tools/editor_nowindow.sh [log file]
W="$(cd "$(dirname "$0")/../.." && pwd)"
rm -f "$W/Temp/UnityLockfile"
export UNITY_MCP_ALLOW_BATCH=1
exec /Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity -batchmode -projectPath "$W" -logFile "${1:-$W/Logs/editor_nowindow.log}"
