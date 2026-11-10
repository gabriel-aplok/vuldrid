struct PerFrame
{
    float4 TransformRow0;

    float4 TransformRow1;

    float4 TransformRow2;

    float4 TransformRow3;
};

ConstantBuffer<PerFrame> Frame : register(b0);

struct VSInput
{
    float3 Position : POSITION0;

    float4 Color : COLOR0;
};

struct VSOutput
{
    float4 Position : SV_Position;

    float4 Color : COLOR0;
};

[shader("vertex")]
VSOutput VSMain(VSInput input)
{
    float4 p = float4(input.Position, 1.0);

    float4 clip =
        p.x * Frame.TransformRow0
        + p.y * Frame.TransformRow1
        + p.z * Frame.TransformRow2
        + p.w * Frame.TransformRow3;

    VSOutput output;
    output.Position = clip;
    output.Color = input.Color;
    return output;
}

[shader("fragment")]
float4 FSMain(VSOutput input) : SV_Target0
{
    return input.Color;
}
