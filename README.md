# vuldrid

vuldrid is a modern cross-platform graphics library for .net focused on vulkan.

it provides a clean and lightweight abstraction layer designed for rendering,
game development, graphics experimentation, and engine development.

## features

- vulkan backend
- cross-platform
- modern .net support
- ?

## installation

install via nuget:

```bash
dotnet add package Trenbankai.Vuldrid
```

Or through the nuget package manager:

```bash
Install-Package Trenbankai.Vuldrid
```

## quick example

```csharp
...
```

## shader compilation

vuldrid uses spir-v shaders.

compile glsl shaders using:

```bash
glslc shader.vert -o shader.vert.spv
glslc shader.frag -o shader.frag.spv
```

or:

```bash
glslangValidator -V shader.vert -o shader.vert.spv
glslangValidator -V shader.frag -o shader.frag.spv
```

or the `compile.sh/compile.bat` script included in the repository.

## requirements

- .net 10 or newer
- vulkan-compatible GPU
- vulkan sdk (recommended for shader compilation)

## platforms

tested on:

- windows
- linux

## Roadmap

- depth/stencil improvements
- texture system
- descriptor abstraction improvements
- validation/debug utilities
- multi-backend support (maybe, since its a fork of veldrid without the other backends)
- better examples and documentation

## license

licensed under the MIT License.

See [LICENSE.txt](LICENSE.txt) for details.
