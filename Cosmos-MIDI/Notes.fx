float NoteLeft;
float NoteRight;
float NoteBorder;
float ScreenAspect;
float KeyboardHeight;
int ScreenWidth;
int ScreenHeight;
int ParticleMode;
int GlowMode;
int OverdrawLimit;
float PlaybackProgress;
int VerticalPianoAboveDefault;
int PanelOnly;

struct NOTE
{
  float start : START;
  float end : END;
  dword colorl : COLORL;
  dword colorr : COLORR;
};

struct PS_IN
{
  float4 pos : SV_POSITION;
  float4 col : COLOR;
  float Overlay : TEXCOORD0;
};

NOTE VS_Note(NOTE input)
{
  input.start = input.start * (1 - KeyboardHeight) + KeyboardHeight;
  input.end = input.end * (1 - KeyboardHeight) + KeyboardHeight;
  return input;
}

float4 NoteClipPosition(float x, float y)
{
  return float4(x * 2 - 1, y * 2 - 1, 0, 1);
}

void EmitQuad(inout TriangleStream<PS_IN> stream, float4 p0, float4 p1, float4 p2, float4 p3, float4 color, float overlay)
{
  PS_IN v = (PS_IN)0;
  v.col = color; v.Overlay = overlay; v.pos = p0; stream.Append(v);
  v.col = color; v.Overlay = overlay; v.pos = p1; stream.Append(v);
  v.col = color; v.Overlay = overlay; v.pos = p2; stream.Append(v);
  stream.RestartStrip();
  v.col = color; v.Overlay = overlay; v.pos = p0; stream.Append(v);
  v.col = color; v.Overlay = overlay; v.pos = p2; stream.Append(v);
  v.col = color; v.Overlay = overlay; v.pos = p3; stream.Append(v);
  stream.RestartStrip();
}

void EmitGradientQuad(inout TriangleStream<PS_IN> stream, float4 p0, float4 p1, float4 p2, float4 p3, float4 leftColor, float4 rightColor, float overlay)
{
  PS_IN v = (PS_IN)0;
  v.Overlay = overlay;
  v.col = leftColor; v.pos = p0; stream.Append(v);
  v.col = leftColor; v.pos = p1; stream.Append(v);
  v.col = rightColor; v.pos = p2; stream.Append(v);
  stream.RestartStrip();
  v.col = leftColor; v.pos = p0; stream.Append(v);
  v.col = rightColor; v.pos = p2; stream.Append(v);
  v.col = rightColor; v.pos = p3; stream.Append(v);
  stream.RestartStrip();
}

void EmitVerticalRollNote(inout TriangleStream<PS_IN> stream, NOTE n, float4 color)
{
  float invRange = 1.0 / max(0.001, 1.0 - KeyboardHeight);
  float x0 = 0.06 + saturate((n.start - KeyboardHeight) * invRange) * 0.92;
  float x1 = 0.06 + saturate((n.end - KeyboardHeight) * invRange) * 0.92;
  float y0 = 0.68 + NoteLeft * 0.27;
  float y1 = 0.68 + NoteRight * 0.27;
  if (x1 - x0 < 0.0015) x1 = x0 + 0.0015;
  if (y1 - y0 < 0.0025) y1 = y0 + 0.0025;
  color.a = max(color.a, 0.86);
  EmitQuad(stream,
    NoteClipPosition(x0, y0), NoteClipPosition(x1, y0),
    NoteClipPosition(x1, y1), NoteClipPosition(x0, y1), color, 1.0);
}

[maxvertexcount(30)]
void GS_Note(point NOTE input[1], inout TriangleStream<PS_IN> OutputStream)
{
  NOTE n = input[0];
  if (PanelOnly != 0)
  {
    EmitQuad(OutputStream,
      float4(-1, 0.30, 0, 1), float4(1, 0.30, 0, 1),
      float4(1, 0.96, 0, 1), float4(-1, 0.96, 0, 1),
    float4(0, 0, 0, 0.78), 2.0);
    return;
  }

  float4 colorl = float4((float)(n.colorl >> 24 & 0xff) / 255.0, (float)(n.colorl >> 16 & 0xff) / 255.0, (float)(n.colorl >> 8 & 0xff) / 255.0, (float)(n.colorl & 0xff) / 255.0);
  float4 colorr = float4((float)(n.colorr >> 24 & 0xff) / 255.0, (float)(n.colorr >> 16 & 0xff) / 255.0, (float)(n.colorr >> 8 & 0xff) / 255.0, (float)(n.colorr & 0xff) / 255.0);
  colorl.a *= colorl.a;
  colorl.a *= colorl.a;
  float4 averageColor = (colorl + colorr) * 0.5;
  PS_IN v = (PS_IN)0;
  v.Overlay = 0;

  if (GlowMode != 0)
  {
    v.col = averageColor; v.col.a *= 0.18;
    v.pos = NoteClipPosition(NoteLeft - 0.004, n.start - 0.003); OutputStream.Append(v);
    v.pos = NoteClipPosition(NoteLeft - 0.004, n.end + 0.003); OutputStream.Append(v);
    v.pos = NoteClipPosition(NoteRight + 0.004, n.end + 0.003); OutputStream.Append(v);
    OutputStream.RestartStrip();
    v.pos = NoteClipPosition(NoteRight + 0.004, n.end + 0.003); OutputStream.Append(v);
    v.pos = NoteClipPosition(NoteRight + 0.004, n.start - 0.003); OutputStream.Append(v);
    v.pos = NoteClipPosition(NoteLeft - 0.004, n.start - 0.003); OutputStream.Append(v);
    OutputStream.RestartStrip();
  }

  if (ParticleMode != 0 && n.start <= PlaybackProgress && n.end >= PlaybackProgress)
  {
    float particleY = KeyboardHeight + 0.018;
    float particleSize = 0.003 + saturate((KeyboardHeight - n.start) * 0.03) * 0.004;
    float particleX = (NoteLeft + NoteRight) * 0.5;
    float particleAlpha = saturate(1.0 - (KeyboardHeight - n.start) * 0.05);
    v.col = averageColor; v.col.a *= particleAlpha;
    v.pos = NoteClipPosition(particleX, particleY + particleSize); OutputStream.Append(v);
    v.pos = NoteClipPosition(particleX - particleSize, particleY); OutputStream.Append(v);
    v.pos = NoteClipPosition(particleX + particleSize, particleY); OutputStream.Append(v);
    OutputStream.RestartStrip();
    v.pos = NoteClipPosition(particleX, particleY); OutputStream.Append(v);
    v.pos = NoteClipPosition(particleX - particleSize, particleY - particleSize); OutputStream.Append(v);
    v.pos = NoteClipPosition(particleX + particleSize, particleY - particleSize); OutputStream.Append(v);
    OutputStream.RestartStrip();
  }

  float noteBorder = 0.00091;
  float noteBorderh = round(noteBorder * ScreenWidth) / max(1, ScreenWidth);
  float noteBorderv = round(noteBorder * ScreenHeight) / max(1, ScreenHeight) / max(0.001, ScreenAspect);
  float borderTop = n.end - noteBorderv;
  float borderBottom = n.start + noteBorderv;
  float borderLeft = NoteLeft + noteBorderh;
  float borderRight = NoteRight - noteBorderh;
  float4 outerLeft = colorl;
  float4 outerRight = colorr;
  outerLeft.rgb = clamp(outerLeft.rgb * 0.2 - 0.05, 0, 1);
  outerRight.rgb = clamp(outerRight.rgb * 0.2 - 0.05, 0, 1);
  EmitGradientQuad(OutputStream,
    NoteClipPosition(NoteLeft, n.start), NoteClipPosition(NoteLeft, n.end),
    NoteClipPosition(NoteRight, n.end), NoteClipPosition(NoteRight, n.start),
    outerLeft, outerRight, 0);
  if (borderTop >= borderBottom && borderRight > borderLeft)
  {
    float4 innerLeft = colorl;
    float4 innerRight = colorr;
    innerLeft.rgb = clamp(innerLeft.rgb + 0.1, 0, 1);
    innerRight.rgb = clamp(innerRight.rgb - 0.3, 0, 1);
    EmitGradientQuad(OutputStream,
      NoteClipPosition(borderLeft, borderBottom), NoteClipPosition(borderLeft, borderTop),
      NoteClipPosition(borderRight, borderTop), NoteClipPosition(borderRight, borderBottom),
      innerLeft, innerRight, 0);
  }

  if (VerticalPianoAboveDefault != 0)
    EmitVerticalRollNote(OutputStream, n, averageColor);
}

float4 PS(PS_IN input) : SV_Target
{
  float panelTop = ScreenHeight * 0.02;
  float panelBottom = ScreenHeight * 0.35;
  if (VerticalPianoAboveDefault != 0 && input.Overlay < 0.5 && input.Overlay > -0.5 && input.pos.y >= panelTop && input.pos.y <= panelBottom)
    discard;
  return input.col;
}
