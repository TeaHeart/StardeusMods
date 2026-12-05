@echo off

DEL /S /Q Graphics\Beings\Bodies\AIGirls
uv run .\.vscode\Qstyle\split_views.py --output=Graphics\Beings\Bodies\AIGirls
