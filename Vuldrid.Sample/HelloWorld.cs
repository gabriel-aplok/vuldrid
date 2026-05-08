using System.Numerics;
using System.Runtime.InteropServices;
using Silk.NET.GLFW;

namespace Vuldrid.Sample;

[StructLayout(LayoutKind.Sequential)]
public struct Vertex(Vector3 position, RgbaFloat color)
{
    public Vector3 Position = position;
    public RgbaFloat Color = color;
}

public sealed unsafe class HelloWorld : IDisposable
{
    private const int WindowWidth = 1280;
    private const int WindowHeight = 720;

    private readonly Glfw _glfw;

    private WindowHandle* _window;

    private GraphicsDevice _graphicsDevice = null!;
    private ResourceFactory _factory = null!;
    private CommandList _commandList = null!;

    private DeviceBuffer _vertexBuffer = null!;
    private DeviceBuffer _indexBuffer = null!;

    private Pipeline _pipeline = null!;

    private bool _disposed;

    public HelloWorld()
    {
        _glfw = Glfw.GetApi();
    }

    public void Run()
    {
        Initialize();
        MainLoop();
    }

    private void Initialize()
    {
        if (!_glfw.Init())
            throw new InvalidOperationException("Failed to initialize GLFW.");

        _glfw.WindowHint(WindowHintClientApi.ClientApi, ClientApi.NoApi);

        _window = _glfw.CreateWindow(WindowWidth, WindowHeight, "Vuldrid Hello World", null, null);

        if (_window is null)
            throw new InvalidOperationException("Failed to create GLFW window.");

        GraphicsDeviceOptions options = new()
        {
            PreferStandardClipSpaceYDirection = true,
            PreferDepthRangeZeroToOne = true,
        };

        SwapchainDescription swapchainDescription = new(
            (IntPtr)_window,
            WindowWidth,
            WindowHeight,
            null,
            true
        );

        _graphicsDevice = GraphicsDevice.CreateVulkan(options, swapchainDescription);
        _factory = _graphicsDevice.ResourceFactory;

        CreateResources();

        _commandList = _factory.CreateCommandList();

        Console.WriteLine("Initialization successful.");
    }

    private void CreateResources()
    {
        CreateBuffers();
        CreatePipeline();
    }

    private void CreateBuffers()
    {
        Vertex[] vertices =
        [
            // Front
            new(new(-0.5f, -0.5f, 0.5f), RgbaFloat.Red),
            new(new(0.5f, -0.5f, 0.5f), RgbaFloat.Green),
            new(new(0.5f, 0.5f, 0.5f), RgbaFloat.Blue),
            new(new(-0.5f, 0.5f, 0.5f), RgbaFloat.Yellow),
            // Back
            new(new(-0.5f, -0.5f, -0.5f), RgbaFloat.Cyan),
            new(new(0.5f, -0.5f, -0.5f), RgbaFloat.Orange),
            new(new(0.5f, 0.5f, -0.5f), RgbaFloat.White),
            new(new(-0.5f, 0.5f, -0.5f), RgbaFloat.Black),
        ];

        ushort[] indices =
        [
            // Front
            0,
            1,
            2,
            2,
            3,
            0,
            // Back
            5,
            4,
            7,
            7,
            6,
            5,
            // Left
            4,
            0,
            3,
            3,
            7,
            4,
            // Right
            1,
            5,
            6,
            6,
            2,
            1,
            // Top
            3,
            2,
            6,
            6,
            7,
            3,
            // Bottom
            4,
            5,
            1,
            1,
            0,
            4,
        ];

        _vertexBuffer = _factory.CreateBuffer(
            new BufferDescription(
                (uint)(vertices.Length * Marshal.SizeOf<Vertex>()),
                BufferUsage.VertexBuffer
            )
        );

        _graphicsDevice.UpdateBuffer(_vertexBuffer, 0, vertices);

        _indexBuffer = _factory.CreateBuffer(
            new BufferDescription((uint)(indices.Length * sizeof(ushort)), BufferUsage.IndexBuffer)
        );

        _graphicsDevice.UpdateBuffer(_indexBuffer, 0, indices);
    }

    private void CreatePipeline()
    {
        string shaderDirectory = Path.Combine(AppContext.BaseDirectory, "Assets", "Shaders");

        byte[] vertexShaderBytes = File.ReadAllBytes(
            Path.Combine(shaderDirectory, "shader.vert.spv")
        );

        byte[] fragmentShaderBytes = File.ReadAllBytes(
            Path.Combine(shaderDirectory, "shader.frag.spv")
        );

        Shader vertexShader = _factory.CreateShader(
            new ShaderDescription(ShaderStages.Vertex, vertexShaderBytes, "main")
        );

        Shader fragmentShader = _factory.CreateShader(
            new ShaderDescription(ShaderStages.Fragment, fragmentShaderBytes, "main")
        );

        GraphicsPipelineDescription pipelineDescription = new()
        {
            BlendState = BlendStateDescription.SingleOverrideBlend,
            DepthStencilState = DepthStencilStateDescription.Disabled,
            RasterizerState = new RasterizerStateDescription(
                FaceCullMode.None,
                PolygonFillMode.Solid,
                FrontFace.Clockwise,
                depthClipEnabled: true,
                scissorTestEnabled: false
            ),
            PrimitiveTopology = PrimitiveTopology.TriangleList,
            ResourceLayouts = [],
            ShaderSet = new ShaderSetDescription(
                [
                    new VertexLayoutDescription(
                        new VertexElementDescription("Position", VertexElementFormat.Float3),
                        new VertexElementDescription("Color", VertexElementFormat.Float4)
                    ),
                ],
                [vertexShader, fragmentShader]
            ),
            Outputs = _graphicsDevice.MainSwapchain.Framebuffer.OutputDescription,
        };

        _pipeline = _factory.CreateGraphicsPipeline(pipelineDescription);

        vertexShader.Dispose();
        fragmentShader.Dispose();
    }

    private void MainLoop()
    {
        while (!_glfw.WindowShouldClose(_window))
        {
            _glfw.PollEvents();

            Draw();
        }
    }

    private void Draw()
    {
        _commandList.Begin();
        _commandList.SetFramebuffer(_graphicsDevice.MainSwapchain.Framebuffer);
        _commandList.SetViewport(0, new Viewport(0, 0, WindowWidth, WindowHeight, 0, 1));
        _commandList.SetScissorRect(0, 0, 0, WindowWidth, WindowHeight);
        _commandList.ClearColorTarget(0, RgbaFloat.Black);
        _commandList.SetPipeline(_pipeline);
        _commandList.SetVertexBuffer(0, _vertexBuffer);
        _commandList.SetIndexBuffer(_indexBuffer, IndexFormat.UInt16);
        _commandList.DrawIndexed(
            indexCount: 36,
            instanceCount: 1,
            indexStart: 0,
            vertexOffset: 0,
            instanceStart: 0
        );
        _commandList.End();

        _graphicsDevice.SubmitCommands(_commandList);
        _graphicsDevice.SwapBuffers();
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _graphicsDevice.WaitForIdle();

        _pipeline.Dispose();

        _vertexBuffer.Dispose();
        _indexBuffer.Dispose();

        _commandList.Dispose();

        _graphicsDevice.Dispose();

        if (_window is not null)
            _glfw.DestroyWindow(_window);

        _glfw.Terminate();

        _disposed = true;

        GC.SuppressFinalize(this);
    }

    ~HelloWorld() => Dispose();
}

static class Program
{
    static void Main()
    {
        using HelloWorld app = new();
        app.Run();
    }
}
