using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Slangc.NET;

namespace Vuldrid.Sample;

public static unsafe class ShaderCompiler
{
    private const string SpirvTarget = "spirv";

    private static readonly StringBuilder Diagnostics = new();

    public static byte[] CompileSpirv(string path, string entryPoint)
    {
        Diagnostics.Clear();

        using SlangSession session = new();
        using SlangCompileRequest request = session.CreateCompileRequest();

        request.SetDiagnosticCallback(&OnDiagnostic, null);

        string[] arguments = [path, "-target", SpirvTarget, "-entry", entryPoint];

        int result = request.ProcessCommandLineArguments(arguments);
        if (result is 0)
            result = request.Compile();

        if (result is not 0)
            throw new InvalidOperationException(
                $"Slang compilation failed for {Path.GetFileName(path)} entry point {entryPoint}.{Environment.NewLine}{Diagnostics}"
            );

        return request.GetResult();
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnDiagnostic(byte* message, void* userData)
    {
        int length = 0;
        while (message[length] is not 0)
            length++;

        Diagnostics.AppendLine(Encoding.UTF8.GetString(message, length));
    }
}
