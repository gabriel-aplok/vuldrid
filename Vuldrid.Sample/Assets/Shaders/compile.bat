@echo off
for %%i in (*.vert *.frag) do (
  echo Compiling %%i...
  glslc "%%~i" -o "%%~i.spv"
)
pause
