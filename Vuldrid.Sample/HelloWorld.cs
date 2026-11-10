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
    private const float FieldOfView = 60f * MathF.PI / 180f;
    private const float NearPlane = 0.1f;
    private const float FarPlane = 100f;
    private const float CameraDistance = 3f;
    private const float RotationSpeed = 60f * MathF.PI / 180f;

    private readonly Glfw _glfw;
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();

    private WindowHandle* _window;

    private GraphicsDevice _graphicsDevice = null!;
    private ResourceFactory _factory = null!;
    private CommandList _commandList = null!;

    private DeviceBuffer _vertexBuffer = null!;
    private DeviceBuffer _indexBuffer = null!;
    private DeviceBuffer _transformBuffer = null!;
    private ResourceLayout _transformLayout = null!;
    private ResourceSet _transformSet = null!;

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
            Debug = true,
            PreferStandardClipSpaceYDirection = true,
            PreferDepthRangeZeroToOne = true,
        };

        SwapchainDescription swapchainDescription = new(
            (IntPtr)_window,
            WindowWidth,
            WindowHeight,
            PixelFormat.R16_UNorm,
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
        CreateTransformResources();
        CreatePipeline();
    }

    private void CreateBuffers()
    {
        // six faces, four corners each, wound counter-clockwise as seen from outside
        Vertex[] vertices =
        [
            // Front (+Z)
            new(new(-0.5f, -0.5f, 0.5f), RgbaFloat.Red),
            new(new(0.5f, -0.5f, 0.5f), RgbaFloat.Red),
            new(new(0.5f, 0.5f, 0.5f), RgbaFloat.Red),
            new(new(-0.5f, 0.5f, 0.5f), RgbaFloat.Red),
            // Back (-Z)
            new(new(0.5f, -0.5f, -0.5f), RgbaFloat.Green),
            new(new(-0.5f, -0.5f, -0.5f), RgbaFloat.Green),
            new(new(-0.5f, 0.5f, -0.5f), RgbaFloat.Green),
            new(new(0.5f, 0.5f, -0.5f), RgbaFloat.Green),
            // Top (+Y)
            new(new(-0.5f, 0.5f, -0.5f), RgbaFloat.CornflowerBlue),
            new(new(-0.5f, 0.5f, 0.5f), RgbaFloat.CornflowerBlue),
            new(new(0.5f, 0.5f, 0.5f), RgbaFloat.CornflowerBlue),
            new(new(0.5f, 0.5f, -0.5f), RgbaFloat.CornflowerBlue),
            // Bottom (-Y)
            new(new(-0.5f, -0.5f, -0.5f), RgbaFloat.Cyan),
            new(new(0.5f, -0.5f, -0.5f), RgbaFloat.Cyan),
            new(new(0.5f, -0.5f, 0.5f), RgbaFloat.Cyan),
            new(new(-0.5f, -0.5f, 0.5f), RgbaFloat.Cyan),
            // Right (+X)
            new(new(0.5f, -0.5f, -0.5f), RgbaFloat.Yellow),
            new(new(0.5f, 0.5f, -0.5f), RgbaFloat.Yellow),
            new(new(0.5f, 0.5f, 0.5f), RgbaFloat.Yellow),
            new(new(0.5f, -0.5f, 0.5f), RgbaFloat.Yellow),
            // Left (-X)
            new(new(-0.5f, -0.5f, 0.5f), RgbaFloat.Grey),
            new(new(-0.5f, 0.5f, 0.5f), RgbaFloat.Grey),
            new(new(-0.5f, 0.5f, -0.5f), RgbaFloat.Grey),
            new(new(-0.5f, -0.5f, -0.5f), RgbaFloat.Grey),
        ];

        ushort[] indices =
        [
            0, 1, 2, 0, 2, 3, // Front
            4, 5, 6, 4, 6, 7, // Back
            8, 9, 10, 8, 10, 11, // Top
            12, 13, 14, 12, 14, 15, // Bottom
            16, 17, 18, 16, 18, 19, // Right
            20, 21, 22, 20, 22, 23, // Left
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

    private void CreateTransformResources()
    {
        _transformBuffer = _factory.CreateBuffer(
            new BufferDescription(64, BufferUsage.UniformBuffer)
        );

        _transformLayout = _factory.CreateResourceLayout(
            new ResourceLayoutDescription(
                new ResourceLayoutElementDescription(
                    "Frame",
                    ResourceKind.UniformBuffer,
                    ShaderStages.Vertex
                )
            )
        );

        _transformSet = _factory.CreateResourceSet(
            new ResourceSetDescription(_transformLayout, _transformBuffer)
        );

        UpdateTransform();
    }

    private void CreatePipeline()
    {
        string shaderPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Shaders", "Shader.slang");

        byte[] vertexShaderBytes = ShaderCompiler.CompileSpirv(shaderPath, "VSMain");

        byte[] fragmentShaderBytes = ShaderCompiler.CompileSpirv(shaderPath, "FSMain");

        Shader vertexShader = _factory.CreateShader(
            new ShaderDescription(ShaderStages.Vertex, vertexShaderBytes, "main")
        );

        Shader fragmentShader = _factory.CreateShader(
            new ShaderDescription(ShaderStages.Fragment, fragmentShaderBytes, "main")
        );

        GraphicsPipelineDescription pipelineDescription = new()
        {
            BlendState = BlendStateDescription.SingleOverrideBlend,
            DepthStencilState = DepthStencilStateDescription.DepthOnlyLessEqual,
            RasterizerState = new RasterizerStateDescription(
                FaceCullMode.Back,
                PolygonFillMode.Solid,
                FrontFace.CounterClockwise,
                depthClipEnabled: true,
                scissorTestEnabled: false
            ),
            PrimitiveTopology = PrimitiveTopology.TriangleList,
            ResourceLayouts = [_transformLayout],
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

    private void UpdateTransform()
    {
        float angle = (float)(_clock.Elapsed.TotalSeconds * RotationSpeed);

        Matrix4x4 model =
            Matrix4x4.CreateRotationX(angle * 0.6f) * Matrix4x4.CreateRotationY(angle);
        Matrix4x4 view = Matrix4x4.CreateTranslation(0f, 0f, -CameraDistance);
        Matrix4x4 projection = Matrix4x4.CreatePerspectiveFieldOfView(
            FieldOfView,
            (float)WindowWidth / WindowHeight,
            NearPlane,
            FarPlane
        );

        // row-major c# matrix, rows uploaded as four plain float4s
        Matrix4x4 transform = model * view * projection;

        _graphicsDevice.UpdateBuffer(_transformBuffer, 0, ref transform);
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
        UpdateTransform();

        _commandList.Begin();
        _commandList.SetFramebuffer(_graphicsDevice.MainSwapchain.Framebuffer);
        _commandList.SetViewport(0, new Viewport(0, 0, WindowWidth, WindowHeight, 0, 1));
        _commandList.SetScissorRect(0, 0, 0, WindowWidth, WindowHeight);
        _commandList.ClearColorTarget(0, RgbaFloat.Black);
        _commandList.ClearDepthStencil(1f);
        _commandList.SetPipeline(_pipeline);
        _commandList.SetGraphicsResourceSet(0, _transformSet);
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
        _transformBuffer.Dispose();
        _transformLayout.Dispose();
        _transformSet.Dispose();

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
