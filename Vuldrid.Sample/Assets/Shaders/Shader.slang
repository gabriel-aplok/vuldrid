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
    float3 position = input.Position;

    // fake camera offset
    position.z += 2.5;

    // simple perspective
    float perspective = 1.0 / position.z;

    VSOutput output;
    output.Position = float4(position.x * perspective, position.y * perspective, position.z * 0.1, 1.0);
    output.Color = input.Color;
    return output;
}

[shader("fragment")]
float4 FSMain(VSOutput input) : SV_Target0
{
    return input.Color;
}
