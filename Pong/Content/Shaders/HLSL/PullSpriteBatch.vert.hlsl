struct SpriteData
{
    float2 Position;
    float2 Size;
    float4 UvRect;
    float4 Color;
};

struct Output
{
    float2 Texcoord : TEXCOORD0;
    float4 Color : TEXCOORD1;
    float4 Position : SV_Position;
};

StructuredBuffer<SpriteData> DataBuffer : register(t0, space0);

cbuffer UniformBlock : register(b0, space1)
{
    float4x4 ViewProjectionMatrix : packoffset(c0);
};

static const uint triangleIndices[6] = { 0, 1, 2, 3, 2, 1 };
static const float2 vertexPos[4] =
{
    { 0.0f, 0.0f },
    { 1.0f, 0.0f },
    { 0.0f, 1.0f },
    { 1.0f, 1.0f }
};

Output main(uint id : SV_VertexID)
{
    uint spriteIndex = id / 6;
    uint vert = triangleIndices[id % 6];
    SpriteData sprite = DataBuffer[spriteIndex];
    
    float2 corner = vertexPos[vert];

    float2 worldPosition = sprite.Position + corner * sprite.Size;
    float2 texcoord = sprite.UvRect.xy + corner * sprite.UvRect.zw;

    Output output;

    output.Position = mul(ViewProjectionMatrix, float4(worldPosition, 0.0f, 1.0f));
    output.Texcoord = texcoord;
    output.Color = sprite.Color;

    return output;
}
