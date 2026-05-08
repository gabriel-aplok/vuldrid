#!/bin/bash

shopt -s nullglob

for f in *.vert *.frag; do
    echo "Compiling $f..."
    glslc "$f" -o "$f.spv"
done

echo "Done."
