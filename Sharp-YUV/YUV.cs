using System;
using System.Runtime.InteropServices;

namespace Sharp_YUV
{
    public partial struct YuvConstants
    {
    }

    public unsafe partial struct YuvConstants
    {
        [NativeTypeName("uint8_t[32]")]
        public fixed byte kUVToB[32];

        [NativeTypeName("uint8_t[32]")]
        public fixed byte kUVToG[32];

        [NativeTypeName("uint8_t[32]")]
        public fixed byte kUVToR[32];

        [NativeTypeName("int16_t[16]")]
        public fixed short kYToRgb[16];

        [NativeTypeName("int16_t[16]")]
        public fixed short kYBiasToRgb[16];
    }

    public partial struct ArgbConstants
    {
    }

    public partial struct ArgbConstants
    {
    }

    public unsafe partial struct ArgbConstants
    {
        [NativeTypeName("uint8_t[32]")]
        public fixed byte kRGBToY[32];

        [NativeTypeName("int16_t[16]")]
        public fixed short kRGBToU[16];

        [NativeTypeName("int16_t[16]")]
        public fixed short kRGBToV[16];

        [NativeTypeName("uint16_t[16]")]
        public fixed ushort kAddY[16];

        [NativeTypeName("uint16_t[16]")]
        public fixed ushort kAddUV[16];
    }

    public partial struct jpeg_common_struct
    {
    }

    public partial struct jpeg_decompress_struct
    {
    }

    public partial struct jpeg_source_mgr
    {
    }

    public enum JpegSubsamplingType
    {
        kJpegYuv420,
        kJpegYuv422,
        kJpegYuv444,
        kJpegYuv400,
        kJpegUnknown,
    }

    public unsafe partial struct Buffer
    {
        [NativeTypeName("const uint8_t *")]
        public byte* data;

        public int len;
    }

    public unsafe partial struct BufferVector
    {
        [NativeTypeName("libyuv::Buffer *")]
        public Buffer* buffers;

        public int len;

        public int pos;
    }

    public partial struct SetJmpErrorMgr
    {
    }

    public enum RotationMode
    {
        kRotate0 = 0,
        kRotate90 = 90,
        kRotate180 = 180,
        kRotate270 = 270,
        kRotateNone = 0,
        kRotateClockwise = 90,
        kRotateCounterClockwise = 270,
    }

    public enum FilterMode
    {
        kFilterNone = 0,
        kFilterLinear = 1,
        kFilterBilinear = 2,
        kFilterBox = 3,
    }

    public enum FourCC
    {
        FOURCC_I420 = unchecked((int)(((uint)('I')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('0') << 24))),
        FOURCC_I422 = unchecked((int)(((uint)('I')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('2') << 24))),
        FOURCC_I444 = unchecked((int)(((uint)('I')) | ((uint)('4') << 8) | ((uint)('4') << 16) | ((uint)('4') << 24))),
        FOURCC_I400 = unchecked((int)(((uint)('I')) | ((uint)('4') << 8) | ((uint)('0') << 16) | ((uint)('0') << 24))),
        FOURCC_NV21 = unchecked((int)(((uint)('N')) | ((uint)('V') << 8) | ((uint)('2') << 16) | ((uint)('1') << 24))),
        FOURCC_NV12 = unchecked((int)(((uint)('N')) | ((uint)('V') << 8) | ((uint)('1') << 16) | ((uint)('2') << 24))),
        FOURCC_YUY2 = unchecked((int)(((uint)('Y')) | ((uint)('U') << 8) | ((uint)('Y') << 16) | ((uint)('2') << 24))),
        FOURCC_UYVY = unchecked((int)(((uint)('U')) | ((uint)('Y') << 8) | ((uint)('V') << 16) | ((uint)('Y') << 24))),
        FOURCC_I010 = unchecked((int)(((uint)('I')) | ((uint)('0') << 8) | ((uint)('1') << 16) | ((uint)('0') << 24))),
        FOURCC_I210 = unchecked((int)(((uint)('I')) | ((uint)('2') << 8) | ((uint)('1') << 16) | ((uint)('0') << 24))),
        FOURCC_M420 = unchecked((int)(((uint)('M')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('0') << 24))),
        FOURCC_ARGB = unchecked((int)(((uint)('A')) | ((uint)('R') << 8) | ((uint)('G') << 16) | ((uint)('B') << 24))),
        FOURCC_BGRA = unchecked((int)(((uint)('B')) | ((uint)('G') << 8) | ((uint)('R') << 16) | ((uint)('A') << 24))),
        FOURCC_ABGR = unchecked((int)(((uint)('A')) | ((uint)('B') << 8) | ((uint)('G') << 16) | ((uint)('R') << 24))),
        FOURCC_AR30 = unchecked((int)(((uint)('A')) | ((uint)('R') << 8) | ((uint)('3') << 16) | ((uint)('0') << 24))),
        FOURCC_AB30 = unchecked((int)(((uint)('A')) | ((uint)('B') << 8) | ((uint)('3') << 16) | ((uint)('0') << 24))),
        FOURCC_AR64 = unchecked((int)(((uint)('A')) | ((uint)('R') << 8) | ((uint)('6') << 16) | ((uint)('4') << 24))),
        FOURCC_AB64 = unchecked((int)(((uint)('A')) | ((uint)('B') << 8) | ((uint)('6') << 16) | ((uint)('4') << 24))),
        FOURCC_24BG = unchecked((int)(((uint)('2')) | ((uint)('4') << 8) | ((uint)('B') << 16) | ((uint)('G') << 24))),
        FOURCC_RAW = unchecked((int)(((uint)('r')) | ((uint)('a') << 8) | ((uint)('w') << 16) | ((uint)(' ') << 24))),
        FOURCC_RGBA = unchecked((int)(((uint)('R')) | ((uint)('G') << 8) | ((uint)('B') << 16) | ((uint)('A') << 24))),
        FOURCC_RGBP = unchecked((int)(((uint)('R')) | ((uint)('G') << 8) | ((uint)('B') << 16) | ((uint)('P') << 24))),
        FOURCC_RGBO = unchecked((int)(((uint)('R')) | ((uint)('G') << 8) | ((uint)('B') << 16) | ((uint)('O') << 24))),
        FOURCC_R444 = unchecked((int)(((uint)('R')) | ((uint)('4') << 8) | ((uint)('4') << 16) | ((uint)('4') << 24))),
        FOURCC_MJPG = unchecked((int)(((uint)('M')) | ((uint)('J') << 8) | ((uint)('P') << 16) | ((uint)('G') << 24))),
        FOURCC_YV12 = unchecked((int)(((uint)('Y')) | ((uint)('V') << 8) | ((uint)('1') << 16) | ((uint)('2') << 24))),
        FOURCC_YV16 = unchecked((int)(((uint)('Y')) | ((uint)('V') << 8) | ((uint)('1') << 16) | ((uint)('6') << 24))),
        FOURCC_YV24 = unchecked((int)(((uint)('Y')) | ((uint)('V') << 8) | ((uint)('2') << 16) | ((uint)('4') << 24))),
        FOURCC_YU12 = unchecked((int)(((uint)('Y')) | ((uint)('U') << 8) | ((uint)('1') << 16) | ((uint)('2') << 24))),
        FOURCC_J420 = unchecked((int)(((uint)('J')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('0') << 24))),
        FOURCC_J422 = unchecked((int)(((uint)('J')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('2') << 24))),
        FOURCC_J444 = unchecked((int)(((uint)('J')) | ((uint)('4') << 8) | ((uint)('4') << 16) | ((uint)('4') << 24))),
        FOURCC_J400 = unchecked((int)(((uint)('J')) | ((uint)('4') << 8) | ((uint)('0') << 16) | ((uint)('0') << 24))),
        FOURCC_F420 = unchecked((int)(((uint)('F')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('0') << 24))),
        FOURCC_F422 = unchecked((int)(((uint)('F')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('2') << 24))),
        FOURCC_F444 = unchecked((int)(((uint)('F')) | ((uint)('4') << 8) | ((uint)('4') << 16) | ((uint)('4') << 24))),
        FOURCC_H420 = unchecked((int)(((uint)('H')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('0') << 24))),
        FOURCC_H422 = unchecked((int)(((uint)('H')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('2') << 24))),
        FOURCC_H444 = unchecked((int)(((uint)('H')) | ((uint)('4') << 8) | ((uint)('4') << 16) | ((uint)('4') << 24))),
        FOURCC_U420 = unchecked((int)(((uint)('U')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('0') << 24))),
        FOURCC_U422 = unchecked((int)(((uint)('U')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('2') << 24))),
        FOURCC_U444 = unchecked((int)(((uint)('U')) | ((uint)('4') << 8) | ((uint)('4') << 16) | ((uint)('4') << 24))),
        FOURCC_F010 = unchecked((int)(((uint)('F')) | ((uint)('0') << 8) | ((uint)('1') << 16) | ((uint)('0') << 24))),
        FOURCC_H010 = unchecked((int)(((uint)('H')) | ((uint)('0') << 8) | ((uint)('1') << 16) | ((uint)('0') << 24))),
        FOURCC_U010 = unchecked((int)(((uint)('U')) | ((uint)('0') << 8) | ((uint)('1') << 16) | ((uint)('0') << 24))),
        FOURCC_F210 = unchecked((int)(((uint)('F')) | ((uint)('2') << 8) | ((uint)('1') << 16) | ((uint)('0') << 24))),
        FOURCC_H210 = unchecked((int)(((uint)('H')) | ((uint)('2') << 8) | ((uint)('1') << 16) | ((uint)('0') << 24))),
        FOURCC_U210 = unchecked((int)(((uint)('U')) | ((uint)('2') << 8) | ((uint)('1') << 16) | ((uint)('0') << 24))),
        FOURCC_P010 = unchecked((int)(((uint)('P')) | ((uint)('0') << 8) | ((uint)('1') << 16) | ((uint)('0') << 24))),
        FOURCC_P210 = unchecked((int)(((uint)('P')) | ((uint)('2') << 8) | ((uint)('1') << 16) | ((uint)('0') << 24))),
        FOURCC_IYUV = unchecked((int)(((uint)('I')) | ((uint)('Y') << 8) | ((uint)('U') << 16) | ((uint)('V') << 24))),
        FOURCC_YU16 = unchecked((int)(((uint)('Y')) | ((uint)('U') << 8) | ((uint)('1') << 16) | ((uint)('6') << 24))),
        FOURCC_YU24 = unchecked((int)(((uint)('Y')) | ((uint)('U') << 8) | ((uint)('2') << 16) | ((uint)('4') << 24))),
        FOURCC_YUYV = unchecked((int)(((uint)('Y')) | ((uint)('U') << 8) | ((uint)('Y') << 16) | ((uint)('V') << 24))),
        FOURCC_YUVS = unchecked((int)(((uint)('y')) | ((uint)('u') << 8) | ((uint)('v') << 16) | ((uint)('s') << 24))),
        FOURCC_HDYC = unchecked((int)(((uint)('H')) | ((uint)('D') << 8) | ((uint)('Y') << 16) | ((uint)('C') << 24))),
        FOURCC_2VUY = unchecked((int)(((uint)('2')) | ((uint)('v') << 8) | ((uint)('u') << 16) | ((uint)('y') << 24))),
        FOURCC_JPEG = unchecked((int)(((uint)('J')) | ((uint)('P') << 8) | ((uint)('E') << 16) | ((uint)('G') << 24))),
        FOURCC_DMB1 = unchecked((int)(((uint)('d')) | ((uint)('m') << 8) | ((uint)('b') << 16) | ((uint)('1') << 24))),
        FOURCC_BA81 = unchecked((int)(((uint)('B')) | ((uint)('A') << 8) | ((uint)('8') << 16) | ((uint)('1') << 24))),
        FOURCC_RGB3 = unchecked((int)(((uint)('R')) | ((uint)('G') << 8) | ((uint)('B') << 16) | ((uint)('3') << 24))),
        FOURCC_BGR3 = unchecked((int)(((uint)('B')) | ((uint)('G') << 8) | ((uint)('R') << 16) | ((uint)('3') << 24))),
        FOURCC_CM32 = unchecked((int)(((uint)(0)) | ((uint)(0) << 8) | ((uint)(0) << 16) | ((uint)(32) << 24))),
        FOURCC_CM24 = unchecked((int)(((uint)(0)) | ((uint)(0) << 8) | ((uint)(0) << 16) | ((uint)(24) << 24))),
        FOURCC_L555 = unchecked((int)(((uint)('L')) | ((uint)('5') << 8) | ((uint)('5') << 16) | ((uint)('5') << 24))),
        FOURCC_L565 = unchecked((int)(((uint)('L')) | ((uint)('5') << 8) | ((uint)('6') << 16) | ((uint)('5') << 24))),
        FOURCC_5551 = unchecked((int)(((uint)('5')) | ((uint)('5') << 8) | ((uint)('5') << 16) | ((uint)('1') << 24))),
        FOURCC_I411 = unchecked((int)(((uint)('I')) | ((uint)('4') << 8) | ((uint)('1') << 16) | ((uint)('1') << 24))),
        FOURCC_Q420 = unchecked((int)(((uint)('Q')) | ((uint)('4') << 8) | ((uint)('2') << 16) | ((uint)('0') << 24))),
        FOURCC_RGGB = unchecked((int)(((uint)('R')) | ((uint)('G') << 8) | ((uint)('G') << 16) | ((uint)('B') << 24))),
        FOURCC_BGGR = unchecked((int)(((uint)('B')) | ((uint)('G') << 8) | ((uint)('G') << 16) | ((uint)('R') << 24))),
        FOURCC_GRBG = unchecked((int)(((uint)('G')) | ((uint)('R') << 8) | ((uint)('B') << 16) | ((uint)('G') << 24))),
        FOURCC_GBRG = unchecked((int)(((uint)('G')) | ((uint)('B') << 8) | ((uint)('R') << 16) | ((uint)('G') << 24))),
        FOURCC_H264 = unchecked((int)(((uint)('H')) | ((uint)('2') << 8) | ((uint)('6') << 16) | ((uint)('4') << 24))),
        FOURCC_ANY = -1,
    }

    public enum FourCCBpp
    {
        FOURCC_BPP_I420 = 12,
        FOURCC_BPP_I422 = 16,
        FOURCC_BPP_I444 = 24,
        FOURCC_BPP_I411 = 12,
        FOURCC_BPP_I400 = 8,
        FOURCC_BPP_NV21 = 12,
        FOURCC_BPP_NV12 = 12,
        FOURCC_BPP_YUY2 = 16,
        FOURCC_BPP_UYVY = 16,
        FOURCC_BPP_M420 = 12,
        FOURCC_BPP_Q420 = 12,
        FOURCC_BPP_ARGB = 32,
        FOURCC_BPP_BGRA = 32,
        FOURCC_BPP_ABGR = 32,
        FOURCC_BPP_RGBA = 32,
        FOURCC_BPP_AR30 = 32,
        FOURCC_BPP_AB30 = 32,
        FOURCC_BPP_AR64 = 64,
        FOURCC_BPP_AB64 = 64,
        FOURCC_BPP_24BG = 24,
        FOURCC_BPP_RAW = 24,
        FOURCC_BPP_RGBP = 16,
        FOURCC_BPP_RGBO = 16,
        FOURCC_BPP_R444 = 16,
        FOURCC_BPP_RGGB = 8,
        FOURCC_BPP_BGGR = 8,
        FOURCC_BPP_GRBG = 8,
        FOURCC_BPP_GBRG = 8,
        FOURCC_BPP_YV12 = 12,
        FOURCC_BPP_YV16 = 16,
        FOURCC_BPP_YV24 = 24,
        FOURCC_BPP_YU12 = 12,
        FOURCC_BPP_J420 = 12,
        FOURCC_BPP_J400 = 8,
        FOURCC_BPP_H420 = 12,
        FOURCC_BPP_H422 = 16,
        FOURCC_BPP_I010 = 15,
        FOURCC_BPP_I210 = 20,
        FOURCC_BPP_H010 = 15,
        FOURCC_BPP_H210 = 20,
        FOURCC_BPP_P010 = 15,
        FOURCC_BPP_P210 = 20,
        FOURCC_BPP_MJPG = 0,
        FOURCC_BPP_H264 = 0,
        FOURCC_BPP_IYUV = 12,
        FOURCC_BPP_YU16 = 16,
        FOURCC_BPP_YU24 = 24,
        FOURCC_BPP_YUYV = 16,
        FOURCC_BPP_YUVS = 16,
        FOURCC_BPP_HDYC = 16,
        FOURCC_BPP_2VUY = 16,
        FOURCC_BPP_JPEG = 1,
        FOURCC_BPP_DMB1 = 1,
        FOURCC_BPP_BA81 = 8,
        FOURCC_BPP_RGB3 = 24,
        FOURCC_BPP_BGR3 = 24,
        FOURCC_BPP_CM32 = 32,
        FOURCC_BPP_CM24 = 24,
        FOURCC_BPP_ANY = 0,
    }

    public static unsafe partial class YUV
    {
        [NativeTypeName("#define LIBYUV_FALSE 0")]
        public const int LIBYUV_FALSE = 0;

        [NativeTypeName("#define LIBYUV_TRUE 1")]
        public const int LIBYUV_TRUE = 1;

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("uint32_t")]
        public static extern uint HashDjb2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint64_t")] ulong count, [NativeTypeName("uint32_t")] uint seed);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("uint64_t")]
        public static extern ulong ComputeHammingDistance([NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("const uint8_t *")] byte* src_b, int count);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("uint32_t")]
        public static extern uint ARGBDetect([NativeTypeName("const uint8_t *")] byte* argb, int stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("uint64_t")]
        public static extern ulong ComputeSumSquareError([NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("const uint8_t *")] byte* src_b, int count);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("uint64_t")]
        public static extern ulong ComputeSumSquareErrorPlane([NativeTypeName("const uint8_t *")] byte* src_a, int stride_a, [NativeTypeName("const uint8_t *")] byte* src_b, int stride_b, int width, int height);

        [NativeTypeName("const int")]
        public const int kMaxPsnr = 128;

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double SumSquareErrorToPsnr([NativeTypeName("uint64_t")] ulong sse, [NativeTypeName("uint64_t")] ulong count);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double CalcFramePsnr([NativeTypeName("const uint8_t *")] byte* src_a, int stride_a, [NativeTypeName("const uint8_t *")] byte* src_b, int stride_b, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double I420Psnr([NativeTypeName("const uint8_t *")] byte* src_y_a, int stride_y_a, [NativeTypeName("const uint8_t *")] byte* src_u_a, int stride_u_a, [NativeTypeName("const uint8_t *")] byte* src_v_a, int stride_v_a, [NativeTypeName("const uint8_t *")] byte* src_y_b, int stride_y_b, [NativeTypeName("const uint8_t *")] byte* src_u_b, int stride_u_b, [NativeTypeName("const uint8_t *")] byte* src_v_b, int stride_v_b, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double CalcFrameSsim([NativeTypeName("const uint8_t *")] byte* src_a, int stride_a, [NativeTypeName("const uint8_t *")] byte* src_b, int stride_b, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern double I420Ssim([NativeTypeName("const uint8_t *")] byte* src_y_a, int stride_y_a, [NativeTypeName("const uint8_t *")] byte* src_u_a, int stride_u_a, [NativeTypeName("const uint8_t *")] byte* src_v_a, int stride_v_a, [NativeTypeName("const uint8_t *")] byte* src_y_b, int stride_y_b, [NativeTypeName("const uint8_t *")] byte* src_u_b, int stride_u_b, [NativeTypeName("const uint8_t *")] byte* src_v_b, int stride_v_b, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444ToI420([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444ToNV12([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444ToNV21([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_vu, int dst_stride_vu, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToI420([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToI444([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToI210([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int MM21ToNV12([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int MM21ToI420([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int MM21ToYUY2([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int dst_stride_yuy2, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int MT2TToP010([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToNV21([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_vu, int dst_stride_vu, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420Copy([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToI444([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010Copy([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToI420([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToI420([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToI422([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I410ToI420([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I410ToI444([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I012ToI420([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I212ToI422([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I212ToI420([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I412ToI444([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I412ToI420([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P010ToNV12([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I410ToI010([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToI010([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToI410([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToI410([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToP010([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToNV12([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToP210([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I012ToP012([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I212ToP212([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I400ToI420([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int J420ToI420([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I400ToNV21([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_vu, int dst_stride_vu, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12ToI420([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV21ToI420([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_vu, int src_stride_vu, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12ToNV24([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV16ToNV24([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P010ToI010([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P012ToI012([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P010ToP410([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P210ToP410([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int YUY2ToI420([NativeTypeName("const uint8_t *")] byte* src_yuy2, int src_stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int UYVYToI420([NativeTypeName("const uint8_t *")] byte* src_uyvy, int src_stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int AYUVToNV12([NativeTypeName("const uint8_t *")] byte* src_ayuv, int src_stride_ayuv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int AYUVToNV21([NativeTypeName("const uint8_t *")] byte* src_ayuv, int src_stride_ayuv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_vu, int dst_stride_vu, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Android420ToI420([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, int src_pixel_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToI420([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToI420Matrix([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, [NativeTypeName("const struct ArgbConstants *")] ArgbConstants* argbconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToI420Alpha([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, [NativeTypeName("uint8_t *")] byte* dst_a, int dst_stride_a, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int BGRAToI420([NativeTypeName("const uint8_t *")] byte* src_bgra, int src_stride_bgra, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ABGRToI420([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGBAToI420([NativeTypeName("const uint8_t *")] byte* src_rgba, int src_stride_rgba, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGB24ToI420([NativeTypeName("const uint8_t *")] byte* src_rgb24, int src_stride_rgb24, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGB24ToJ420([NativeTypeName("const uint8_t *")] byte* src_rgb24, int src_stride_rgb24, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RAWToI420([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RAWToI444([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RAWToJ420([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RAWToJ444([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGB565ToI420([NativeTypeName("const uint8_t *")] byte* src_rgb565, int src_stride_rgb565, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGB1555ToI420([NativeTypeName("const uint8_t *")] byte* src_argb1555, int src_stride_argb1555, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGB4444ToI420([NativeTypeName("const uint8_t *")] byte* src_argb4444, int src_stride_argb4444, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGB24ToJ400([NativeTypeName("const uint8_t *")] byte* src_rgb24, int src_stride_rgb24, [NativeTypeName("uint8_t *")] byte* dst_yj, int dst_stride_yj, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RAWToJ400([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_yj, int dst_stride_yj, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int MJPGToI420([NativeTypeName("const uint8_t *")] byte* sample, [NativeTypeName("size_t")] UIntPtr sample_size, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int src_width, int src_height, int dst_width, int dst_height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int MJPGToNV21([NativeTypeName("const uint8_t *")] byte* sample, [NativeTypeName("size_t")] UIntPtr sample_size, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_vu, int dst_stride_vu, int src_width, int src_height, int dst_width, int dst_height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int MJPGToNV12([NativeTypeName("const uint8_t *")] byte* sample, [NativeTypeName("size_t")] UIntPtr sample_size, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int src_width, int src_height, int dst_width, int dst_height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int MJPGSize([NativeTypeName("const uint8_t *")] byte* sample, [NativeTypeName("size_t")] UIntPtr sample_size, int* width, int* height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ConvertToI420([NativeTypeName("const uint8_t *")] byte* sample, [NativeTypeName("size_t")] UIntPtr sample_size, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int crop_x, int crop_y, int src_width, int src_height, int crop_width, int crop_height, [NativeTypeName("enum RotationMode")] RotationMode rotation, [NativeTypeName("uint32_t")] uint fourcc);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBCopy([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int J420ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int J420ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H420ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H420ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U420ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U420ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int J422ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int J422ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H422ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H422ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U422ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U422ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int J444ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int J444ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H444ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H444ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U444ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U444ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444ToRGB24([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444ToRAW([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_raw, int dst_stride_raw, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToARGB([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToABGR([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H010ToARGB([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H010ToABGR([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U010ToARGB([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U010ToABGR([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToARGB([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToABGR([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H210ToARGB([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H210ToABGR([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U210ToARGB([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U210ToABGR([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420AlphaToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420AlphaToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422AlphaToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422AlphaToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444AlphaToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444AlphaToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I400ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int J400ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV21ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_vu, int src_stride_vu, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV21ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_vu, int src_stride_vu, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12ToRGB24([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV21ToRGB24([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_vu, int src_stride_vu, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV21ToYUV24([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_vu, int src_stride_vu, [NativeTypeName("uint8_t *")] byte* dst_yuv24, int dst_stride_yuv24, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12ToRAW([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_raw, int dst_stride_raw, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV21ToRAW([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_vu, int src_stride_vu, [NativeTypeName("uint8_t *")] byte* dst_raw, int dst_stride_raw, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int YUY2ToARGB([NativeTypeName("const uint8_t *")] byte* src_yuy2, int src_stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int UYVYToARGB([NativeTypeName("const uint8_t *")] byte* src_uyvy, int src_stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToAR30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H010ToAR30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToAB30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ab30, int dst_stride_ab30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H010ToAB30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ab30, int dst_stride_ab30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U010ToAR30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U010ToAB30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ab30, int dst_stride_ab30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToAR30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToAB30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ab30, int dst_stride_ab30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H210ToAR30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H210ToAB30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ab30, int dst_stride_ab30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U210ToAR30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int U210ToAB30([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ab30, int dst_stride_ab30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int BGRAToARGB([NativeTypeName("const uint8_t *")] byte* src_bgra, int src_stride_bgra, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ABGRToARGB([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGBAToARGB([NativeTypeName("const uint8_t *")] byte* src_rgba, int src_stride_rgba, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGB24ToARGB([NativeTypeName("const uint8_t *")] byte* src_rgb24, int src_stride_rgb24, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RAWToARGB([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RAWToRGBA([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_rgba, int dst_stride_rgba, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGB565ToARGB([NativeTypeName("const uint8_t *")] byte* src_rgb565, int src_stride_rgb565, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGB1555ToARGB([NativeTypeName("const uint8_t *")] byte* src_argb1555, int src_stride_argb1555, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGB4444ToARGB([NativeTypeName("const uint8_t *")] byte* src_argb4444, int src_stride_argb4444, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int AR30ToARGB([NativeTypeName("const uint8_t *")] byte* src_ar30, int src_stride_ar30, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int AR30ToABGR([NativeTypeName("const uint8_t *")] byte* src_ar30, int src_stride_ar30, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int AR30ToAB30([NativeTypeName("const uint8_t *")] byte* src_ar30, int src_stride_ar30, [NativeTypeName("uint8_t *")] byte* dst_ab30, int dst_stride_ab30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int AR64ToARGB([NativeTypeName("const uint16_t *")] ushort* src_ar64, int src_stride_ar64, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int AB64ToARGB([NativeTypeName("const uint16_t *")] ushort* src_ab64, int src_stride_ab64, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int AR64ToAB64([NativeTypeName("const uint16_t *")] ushort* src_ar64, int src_stride_ar64, [NativeTypeName("uint16_t *")] ushort* dst_ab64, int dst_stride_ab64, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int MJPGToARGB([NativeTypeName("const uint8_t *")] byte* sample, [NativeTypeName("size_t")] UIntPtr sample_size, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int src_width, int src_height, int dst_width, int dst_height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Android420ToARGB([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, int src_pixel_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Android420ToABGR([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, int src_pixel_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12ToRGB565([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int dst_stride_rgb565, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToBGRA([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_bgra, int dst_stride_bgra, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToRGBA([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgba, int dst_stride_rgba, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToBGRA([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_bgra, int dst_stride_bgra, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToRGBA([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgba, int dst_stride_rgba, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToRGB24([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToRAW([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_raw, int dst_stride_raw, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H420ToRGB24([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H420ToRAW([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_raw, int dst_stride_raw, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int J420ToRGB24([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int J420ToRAW([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_raw, int dst_stride_raw, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToRGB24([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToRAW([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_raw, int dst_stride_raw, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToRGB565([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int dst_stride_rgb565, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int J420ToRGB565([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int dst_stride_rgb565, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H420ToRGB565([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int dst_stride_rgb565, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToRGB565([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int dst_stride_rgb565, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToRGB565Dither([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int dst_stride_rgb565, [NativeTypeName("const uint8_t *")] byte* dither4x4, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToARGB1555([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb1555, int dst_stride_argb1555, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToARGB4444([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb4444, int dst_stride_argb4444, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToAR30([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToAB30([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ab30, int dst_stride_ab30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H420ToAR30([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int H420ToAB30([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ab30, int dst_stride_ab30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444ToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444ToRGB24Matrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToAR30Matrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToAR30Matrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I410ToAR30Matrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToARGBMatrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I012ToAR30Matrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I012ToARGBMatrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToARGBMatrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I410ToARGBMatrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P010ToARGBMatrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P210ToARGBMatrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P010ToAR30Matrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P210ToAR30Matrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420AlphaToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422AlphaToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444AlphaToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010AlphaToARGBMatrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("const uint16_t *")] ushort* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210AlphaToARGBMatrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("const uint16_t *")] ushort* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I410AlphaToARGBMatrix([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("const uint16_t *")] ushort* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, int attenuate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12ToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV21ToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_vu, int src_stride_vu, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12ToRGB565Matrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int dst_stride_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12ToRGB24Matrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV21ToRGB24Matrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_vu, int src_stride_vu, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int YUY2ToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_yuy2, int src_stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int UYVYToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_uyvy, int src_stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Android420ToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, int src_pixel_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToRGBAMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgba, int dst_stride_rgba, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToRGBAMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgba, int dst_stride_rgba, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToRGB24Matrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToRGB24Matrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToRGB565Matrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int dst_stride_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToRGB565Matrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int dst_stride_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToAR30Matrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I400ToARGBMatrix([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToARGBMatrixFilter([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToARGBMatrixFilter([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToRGB24MatrixFilter([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToRGB24MatrixFilter([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToAR30MatrixFilter([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToAR30MatrixFilter([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010ToARGBMatrixFilter([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210ToARGBMatrixFilter([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420AlphaToARGBMatrixFilter([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, int attenuate, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422AlphaToARGBMatrixFilter([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, int attenuate, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010AlphaToARGBMatrixFilter([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("const uint16_t *")] ushort* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, int attenuate, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210AlphaToARGBMatrixFilter([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("const uint16_t *")] ushort* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, int attenuate, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P010ToARGBMatrixFilter([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P210ToARGBMatrixFilter([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P010ToAR30MatrixFilter([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int P210ToAR30MatrixFilter([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width, int height, [NativeTypeName("enum FilterMode")] FilterMode filter);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ConvertToARGB([NativeTypeName("const uint8_t *")] byte* sample, [NativeTypeName("size_t")] UIntPtr sample_size, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int crop_x, int crop_y, int src_width, int src_height, int crop_width, int crop_height, [NativeTypeName("enum RotationMode")] RotationMode rotation, [NativeTypeName("uint32_t")] uint fourcc);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToI010([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToI012([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToI422([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I400Copy([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToNV12([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToNV21([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_vu, int dst_stride_vu, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToYUY2([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int dst_stride_yuy2, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToUYVY([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_uyvy, int dst_stride_uyvy, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ConvertFromI420([NativeTypeName("const uint8_t *")] byte* y, int y_stride, [NativeTypeName("const uint8_t *")] byte* u, int u_stride, [NativeTypeName("const uint8_t *")] byte* v, int v_stride, [NativeTypeName("uint8_t *")] byte* dst_sample, int dst_sample_stride, int width, int height, [NativeTypeName("uint32_t")] uint fourcc);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToBGRA([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_bgra, int dst_stride_bgra, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToABGR([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_abgr, int dst_stride_abgr, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToRGBA([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_rgba, int dst_stride_rgba, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ABGRToAR30([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToAR30([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToRGB24([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToRAW([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_raw, int dst_stride_raw, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToRGB565([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int dst_stride_rgb565, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToRGB565Dither([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int dst_stride_rgb565, [NativeTypeName("const uint8_t *")] byte* dither4x4, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToARGB1555([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb1555, int dst_stride_argb1555, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToARGB4444([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb4444, int dst_stride_argb4444, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToI444([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToI444Matrix([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, [NativeTypeName("const struct ArgbConstants *")] ArgbConstants* argbconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToAR64([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int dst_stride_ar64, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToAB64([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint16_t *")] ushort* dst_ab64, int dst_stride_ab64, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToI422([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToI422Matrix([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, [NativeTypeName("const struct ArgbConstants *")] ArgbConstants* argbconstants, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToJ420([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_yj, int dst_stride_yj, [NativeTypeName("uint8_t *")] byte* dst_uj, int dst_stride_uj, [NativeTypeName("uint8_t *")] byte* dst_vj, int dst_stride_vj, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToJ422([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_yj, int dst_stride_yj, [NativeTypeName("uint8_t *")] byte* dst_uj, int dst_stride_uj, [NativeTypeName("uint8_t *")] byte* dst_vj, int dst_stride_vj, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToJ444([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_yj, int dst_stride_yj, [NativeTypeName("uint8_t *")] byte* dst_uj, int dst_stride_uj, [NativeTypeName("uint8_t *")] byte* dst_vj, int dst_stride_vj, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToJ400([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_yj, int dst_stride_yj, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ABGRToJ420([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_yj, int dst_stride_yj, [NativeTypeName("uint8_t *")] byte* dst_uj, int dst_stride_uj, [NativeTypeName("uint8_t *")] byte* dst_vj, int dst_stride_vj, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ABGRToJ422([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_yj, int dst_stride_yj, [NativeTypeName("uint8_t *")] byte* dst_uj, int dst_stride_uj, [NativeTypeName("uint8_t *")] byte* dst_vj, int dst_stride_vj, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ABGRToJ400([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_yj, int dst_stride_yj, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGBAToJ400([NativeTypeName("const uint8_t *")] byte* src_rgba, int src_stride_rgba, [NativeTypeName("uint8_t *")] byte* dst_yj, int dst_stride_yj, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToI400([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToG([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_g, int dst_stride_g, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToNV12([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToNV21([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_vu, int dst_stride_vu, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ABGRToNV12([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ABGRToNV21([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_vu, int dst_stride_vu, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToYUY2([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int dst_stride_yuy2, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBToUYVY([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_uyvy, int dst_stride_uyvy, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RAWToJNV21([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_vu, int dst_stride_vu, int width, int height);

        [NativeTypeName("const int")]
        public const int kCpuInitialized = 0x1;

        [NativeTypeName("const int")]
        public const int kCpuHasARM = 0x2;

        [NativeTypeName("const int")]
        public const int kCpuHasNEON = 0x100;

        [NativeTypeName("const int")]
        public const int kCpuHasNeonDotProd = 0x200;

        [NativeTypeName("const int")]
        public const int kCpuHasNeonI8MM = 0x400;

        [NativeTypeName("const int")]
        public const int kCpuHasSVE = 0x800;

        [NativeTypeName("const int")]
        public const int kCpuHasSVE2 = 0x1000;

        [NativeTypeName("const int")]
        public const int kCpuHasSME = 0x2000;

        [NativeTypeName("const int")]
        public const int kCpuHasSME2 = 0x4000;

        [NativeTypeName("const int")]
        public const int kCpuHasSVEF32MM = 0x8000;

        [NativeTypeName("const int")]
        public const int kCpuHasRISCV = 0x4;

        [NativeTypeName("const int")]
        public const int kCpuHasRVV = 0x100;

        [NativeTypeName("const int")]
        public const int kCpuHasRVVZVFH = 0x200;

        [NativeTypeName("const int")]
        public const int kCpuHasX86 = 0x8;

        [NativeTypeName("const int")]
        public const int kCpuHasSSE2 = 0x100;

        [NativeTypeName("const int")]
        public const int kCpuHasSSSE3 = 0x200;

        [NativeTypeName("const int")]
        public const int kCpuHasSSE41 = 0x400;

        [NativeTypeName("const int")]
        public const int kCpuHasSSE42 = 0x800;

        [NativeTypeName("const int")]
        public const int kCpuHasAVX = 0x1000;

        [NativeTypeName("const int")]
        public const int kCpuHasAVX2 = 0x2000;

        [NativeTypeName("const int")]
        public const int kCpuHasERMS = 0x4000;

        [NativeTypeName("const int")]
        public const int kCpuHasFSMR = 0x8000;

        [NativeTypeName("const int")]
        public const int kCpuHasFMA3 = 0x10000;

        [NativeTypeName("const int")]
        public const int kCpuHasF16C = 0x20000;

        [NativeTypeName("const int")]
        public const int kCpuHasAVX512BW = 0x40000;

        [NativeTypeName("const int")]
        public const int kCpuHasAVX512VL = 0x80000;

        [NativeTypeName("const int")]
        public const int kCpuHasAVX512VNNI = 0x100000;

        [NativeTypeName("const int")]
        public const int kCpuHasAVX512VBMI = 0x200000;

        [NativeTypeName("const int")]
        public const int kCpuHasAVX512VBMI2 = 0x400000;

        [NativeTypeName("const int")]
        public const int kCpuHasAVX512VBITALG = 0x800000;

        [NativeTypeName("const int")]
        public const int kCpuHasAVX10 = 0x1000000;

        [NativeTypeName("const int")]
        public const int kCpuHasAVX10_2 = 0x2000000;

        [NativeTypeName("const int")]
        public const int kCpuHasAVXVNNI = 0x4000000;

        [NativeTypeName("const int")]
        public const int kCpuHasAVXVNNIINT8 = 0x8000000;

        [NativeTypeName("const int")]
        public const int kCpuHasAMXINT8 = 0x10000000;

        [NativeTypeName("const int")]
        public const int kCpuHasLOONGARCH = 0x20;

        [NativeTypeName("const int")]
        public const int kCpuHasLSX = 0x100;

        [NativeTypeName("const int")]
        public const int kCpuHasLASX = 0x200;

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int InitCpuFlags();

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ArmCpuCaps([NativeTypeName("const char *")] sbyte* cpuinfo_name);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RiscvCpuCaps([NativeTypeName("const char *")] sbyte* cpuinfo_name);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int AArch64CpuCaps();

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int MaskCpuFlags(int enable_flags);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CpuId(int info_eax, int info_ecx, int* cpu_info);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ValidateJpeg([NativeTypeName("const uint8_t *")] byte* sample, [NativeTypeName("size_t")] UIntPtr sample_size);

        [NativeTypeName("const uint32_t")]
        public const uint kUnknownDataSize = 0xFFFFFFFF;

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyPlane([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyPlane_16([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert16To8Plane([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int scale, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To16Plane([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, int scale, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To8Plane([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int scale, int bias, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetPlane([NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height, [NativeTypeName("uint32_t")] uint value);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int DetilePlane([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height, int tile_height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int DetilePlane_16([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, int width, int height, int tile_height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileSplitUVPlane([NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height, int tile_height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileToYUY2([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int dst_stride_yuy2, int width, int height, int tile_height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVPlane([NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVPlane([NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVPlane_16([NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height, int depth);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVPlane_16([NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_uv, int dst_stride_uv, int width, int height, int depth);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ConvertToMSBPlane_16([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, int width, int height, int depth);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ConvertToLSBPlane_16([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, int width, int height, int depth);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfMergeUVPlane([NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SwapUVPlane([NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_vu, int dst_stride_vu, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRGBPlane([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_r, int dst_stride_r, [NativeTypeName("uint8_t *")] byte* dst_g, int dst_stride_g, [NativeTypeName("uint8_t *")] byte* dst_b, int dst_stride_b, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeRGBPlane([NativeTypeName("const uint8_t *")] byte* src_r, int src_stride_r, [NativeTypeName("const uint8_t *")] byte* src_g, int src_stride_g, [NativeTypeName("const uint8_t *")] byte* src_b, int src_stride_b, [NativeTypeName("uint8_t *")] byte* dst_rgb, int dst_stride_rgb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitARGBPlane([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_r, int dst_stride_r, [NativeTypeName("uint8_t *")] byte* dst_g, int dst_stride_g, [NativeTypeName("uint8_t *")] byte* dst_b, int dst_stride_b, [NativeTypeName("uint8_t *")] byte* dst_a, int dst_stride_a, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGBPlane([NativeTypeName("const uint8_t *")] byte* src_r, int src_stride_r, [NativeTypeName("const uint8_t *")] byte* src_g, int src_stride_g, [NativeTypeName("const uint8_t *")] byte* src_b, int src_stride_b, [NativeTypeName("const uint8_t *")] byte* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR30Plane([NativeTypeName("const uint16_t *")] ushort* src_r, int src_stride_r, [NativeTypeName("const uint16_t *")] ushort* src_g, int src_stride_g, [NativeTypeName("const uint16_t *")] ushort* src_b, int src_stride_b, [NativeTypeName("uint8_t *")] byte* dst_ar30, int dst_stride_ar30, int width, int height, int depth);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeAR64Plane([NativeTypeName("const uint16_t *")] ushort* src_r, int src_stride_r, [NativeTypeName("const uint16_t *")] ushort* src_g, int src_stride_g, [NativeTypeName("const uint16_t *")] ushort* src_b, int src_stride_b, [NativeTypeName("const uint16_t *")] ushort* src_a, int src_stride_a, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int dst_stride_ar64, int width, int height, int depth);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGB16To8Plane([NativeTypeName("const uint16_t *")] ushort* src_r, int src_stride_r, [NativeTypeName("const uint16_t *")] ushort* src_g, int src_stride_g, [NativeTypeName("const uint16_t *")] ushort* src_b, int src_stride_b, [NativeTypeName("const uint16_t *")] ushort* src_a, int src_stride_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height, int depth);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I400ToI400([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422Copy([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444Copy([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210Copy([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I410Copy([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12Copy([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV21Copy([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_vu, int src_stride_vu, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_vu, int dst_stride_vu, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int YUY2ToI422([NativeTypeName("const uint8_t *")] byte* src_yuy2, int src_stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int UYVYToI422([NativeTypeName("const uint8_t *")] byte* src_uyvy, int src_stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int YUY2ToNV12([NativeTypeName("const uint8_t *")] byte* src_yuy2, int src_stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int UYVYToNV12([NativeTypeName("const uint8_t *")] byte* src_uyvy, int src_stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV21ToNV12([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_vu, int src_stride_vu, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int YUY2ToY([NativeTypeName("const uint8_t *")] byte* src_yuy2, int src_stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int UYVYToY([NativeTypeName("const uint8_t *")] byte* src_uyvy, int src_stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420ToI400([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420Mirror([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I400Mirror([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12Mirror([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBMirror([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGB24Mirror([NativeTypeName("const uint8_t *")] byte* src_rgb24, int src_stride_rgb24, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorPlane([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVPlane([NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RAWToRGB24([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int dst_stride_rgb24, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420Rect([NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int x, int y, int width, int height, int value_y, int value_u, int value_v);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBRect([NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int dst_x, int dst_y, int width, int height, [NativeTypeName("uint32_t")] uint value);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBGrayTo([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBGray([NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int dst_x, int dst_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBSepia([NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int dst_x, int dst_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBColorMatrix([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const int8_t *")] sbyte* matrix_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGBColorMatrix([NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const int8_t *")] sbyte* matrix_rgb, int dst_x, int dst_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBColorTable([NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const uint8_t *")] byte* table_argb, int dst_x, int dst_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RGBColorTable([NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const uint8_t *")] byte* table_argb, int dst_x, int dst_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBLumaColorTable([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const uint8_t *")] byte* luma, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBPolynomial([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const float *")] float* poly, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int HalfFloatPlane([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, float scale, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ByteToFloat([NativeTypeName("const uint8_t *")] byte* src_y, float* dst_y, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBQuantize([NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int scale, int interval_size, int interval_offset, int dst_x, int dst_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBCopyAlpha([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBExtractAlpha([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_a, int dst_stride_a, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBCopyYToAlpha([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBBlend([NativeTypeName("const uint8_t *")] byte* src_argb0, int src_stride_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, int src_stride_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int BlendPlane([NativeTypeName("const uint8_t *")] byte* src_y0, int src_stride_y0, [NativeTypeName("const uint8_t *")] byte* src_y1, int src_stride_y1, [NativeTypeName("const uint8_t *")] byte* alpha, int alpha_stride, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420Blend([NativeTypeName("const uint8_t *")] byte* src_y0, int src_stride_y0, [NativeTypeName("const uint8_t *")] byte* src_u0, int src_stride_u0, [NativeTypeName("const uint8_t *")] byte* src_v0, int src_stride_v0, [NativeTypeName("const uint8_t *")] byte* src_y1, int src_stride_y1, [NativeTypeName("const uint8_t *")] byte* src_u1, int src_stride_u1, [NativeTypeName("const uint8_t *")] byte* src_v1, int src_stride_v1, [NativeTypeName("const uint8_t *")] byte* alpha, int alpha_stride, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBMultiply([NativeTypeName("const uint8_t *")] byte* src_argb0, int src_stride_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, int src_stride_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBAdd([NativeTypeName("const uint8_t *")] byte* src_argb0, int src_stride_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, int src_stride_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBSubtract([NativeTypeName("const uint8_t *")] byte* src_argb0, int src_stride_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, int src_stride_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToYUY2([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int dst_stride_yuy2, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422ToUYVY([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_uyvy, int dst_stride_uyvy, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBAttenuate([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBUnattenuate([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBComputeCumulativeSum([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("int32_t *")] int* dst_cumsum, int dst_stride32_cumsum, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBBlur([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("int32_t *")] int* dst_cumsum, int dst_stride32_cumsum, int width, int height, int radius);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int GaussPlane_F32([NativeTypeName("const float *")] float* src, int src_stride, float* dst, int dst_stride, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBShade([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height, [NativeTypeName("uint32_t")] uint value);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int InterpolatePlane([NativeTypeName("const uint8_t *")] byte* src0, int src_stride0, [NativeTypeName("const uint8_t *")] byte* src1, int src_stride1, [NativeTypeName("uint8_t *")] byte* dst, int dst_stride, int width, int height, int interpolation);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int InterpolatePlane_16([NativeTypeName("const uint16_t *")] ushort* src0, int src_stride0, [NativeTypeName("const uint16_t *")] ushort* src1, int src_stride1, [NativeTypeName("uint16_t *")] ushort* dst, int dst_stride, int width, int height, int interpolation);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBInterpolate([NativeTypeName("const uint8_t *")] byte* src_argb0, int src_stride_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, int src_stride_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height, int interpolation);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420Interpolate([NativeTypeName("const uint8_t *")] byte* src0_y, int src0_stride_y, [NativeTypeName("const uint8_t *")] byte* src0_u, int src0_stride_u, [NativeTypeName("const uint8_t *")] byte* src0_v, int src0_stride_v, [NativeTypeName("const uint8_t *")] byte* src1_y, int src1_stride_y, [NativeTypeName("const uint8_t *")] byte* src1_u, int src1_stride_u, [NativeTypeName("const uint8_t *")] byte* src1_v, int src1_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height, int interpolation);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBShuffle([NativeTypeName("const uint8_t *")] byte* src_bgra, int src_stride_bgra, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("const uint8_t *")] byte* shuffler, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int AR64Shuffle([NativeTypeName("const uint16_t *")] ushort* src_ar64, int src_stride_ar64, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int dst_stride_ar64, [NativeTypeName("const uint8_t *")] byte* shuffler, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBSobelToPlane([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBSobel([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBSobelXY([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420Rotate([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height, [NativeTypeName("enum RotationMode")] RotationMode mode);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422Rotate([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height, [NativeTypeName("enum RotationMode")] RotationMode mode);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444Rotate([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height, [NativeTypeName("enum RotationMode")] RotationMode mode);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I010Rotate([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height, [NativeTypeName("enum RotationMode")] RotationMode mode);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I210Rotate([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height, [NativeTypeName("enum RotationMode")] RotationMode mode);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I410Rotate([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int width, int height, [NativeTypeName("enum RotationMode")] RotationMode mode);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12ToI420Rotate([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height, [NativeTypeName("enum RotationMode")] RotationMode mode);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Android420ToI420Rotate([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, int src_pixel_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height, [NativeTypeName("enum RotationMode")] RotationMode rotation);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RotatePlane([NativeTypeName("const uint8_t *")] byte* src, int src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_stride, int width, int height, [NativeTypeName("enum RotationMode")] RotationMode mode);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RotatePlane90([NativeTypeName("const uint8_t *")] byte* src, int src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_stride, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RotatePlane180([NativeTypeName("const uint8_t *")] byte* src, int src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_stride, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RotatePlane270([NativeTypeName("const uint8_t *")] byte* src, int src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_stride, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int RotatePlane_16([NativeTypeName("const uint16_t *")] ushort* src, int src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_stride, int width, int height, [NativeTypeName("enum RotationMode")] RotationMode mode);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int SplitRotateUV([NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int width, int height, [NativeTypeName("enum RotationMode")] RotationMode mode);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRotateUV90([NativeTypeName("const uint8_t *")] byte* src, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_a, int dst_stride_a, [NativeTypeName("uint8_t *")] byte* dst_b, int dst_stride_b, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRotateUV180([NativeTypeName("const uint8_t *")] byte* src, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_a, int dst_stride_a, [NativeTypeName("uint8_t *")] byte* dst_b, int dst_stride_b, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRotateUV270([NativeTypeName("const uint8_t *")] byte* src, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_a, int dst_stride_a, [NativeTypeName("uint8_t *")] byte* dst_b, int dst_stride_b, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void TransposePlane([NativeTypeName("const uint8_t *")] byte* src, int src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_stride, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitTransposeUV([NativeTypeName("const uint8_t *")] byte* src, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_a, int dst_stride_a, [NativeTypeName("uint8_t *")] byte* dst_b, int dst_stride_b, int width, int height);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBRotate([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int src_width, int src_height, [NativeTypeName("enum RotationMode")] RotationMode mode);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210AlphaToARGBRow_NEON([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210AlphaToARGBRow_SVE2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210AlphaToARGBRow_SME([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410AlphaToARGBRow_NEON([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410AlphaToARGBRow_SVE2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410AlphaToARGBRow_SME([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToRGB24Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToRGB24Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToRGB24Row_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToARGBRow_NEON([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToARGBRow_SVE2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToARGBRow_SME([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToARGBRow_NEON([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToARGBRow_SVE2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToARGBRow_SME([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToAR30Row_NEON([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToAR30Row_SVE2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToAR30Row_SME([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToAR30Row_NEON([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToAR30Row_SVE2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToAR30Row_SME([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToARGBRow_NEON([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToARGBRow_SVE2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToARGBRow_SME([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToAR30Row_NEON([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToAR30Row_SVE2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToAR30Row_SME([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToAR30Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToAR30Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToAR30Row_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444AlphaToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444AlphaToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444AlphaToARGBRow_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgba, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgba, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgba, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb1555, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb1555, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb1555, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb4444, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb4444, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb4444, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB565Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB24Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB24Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB24Row_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToRGB24Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToRGB24Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToRGB24Row_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToYUV24Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_yuv24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToARGBRow_SME([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToARGBRow_SME([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444AlphaToARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToRGB24Row_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgba, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb4444, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb4444, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb1555, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb1555, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB565Row_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB565Row_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB24Row_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToRGB24Row_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_bgra, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_NEON([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_RVV([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_RVV([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_LSX([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_LSX([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_LASX([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_LASX([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJ444Row_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJ444Row_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_SME([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_SME([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_NEON([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_uj, [NativeTypeName("uint8_t *")] byte* dst_vj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_uj, [NativeTypeName("uint8_t *")] byte* dst_vj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_uj, [NativeTypeName("uint8_t *")] byte* dst_vj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_SME([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_uj, [NativeTypeName("uint8_t *")] byte* dst_vj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_bgra, int src_stride_bgra, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_bgra, int src_stride_bgra, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_bgra, int src_stride_bgra, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_SME([NativeTypeName("const uint8_t *")] byte* src_bgra, int src_stride_bgra, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_SME([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgba, int src_stride_rgba, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_rgba, int src_stride_rgba, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_rgba, int src_stride_rgba, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_SME([NativeTypeName("const uint8_t *")] byte* src_rgba, int src_stride_rgba, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgb24, int src_stride_rgb24, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToUVJRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgb24, int src_stride_rgb24, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToUVJRow_NEON([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgb565, int src_stride_rgb565, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb1555, int src_stride_argb1555, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb4444, int src_stride_argb4444, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_bgra, int src_stride_bgra, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_rgba, int src_stride_rgba, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb1555, int src_stride_argb1555, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToUVRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb1555, int src_stride_argb1555, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_rgb565, int src_stride_rgb565, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToUVRow_LASX([NativeTypeName("const uint8_t *")] byte* src_rgb565, int src_stride_rgb565, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_rgb24, int src_stride_rgb24, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToUVRow_LASX([NativeTypeName("const uint8_t *")] byte* src_rgb24, int src_stride_rgb24, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToUVRow_LASX([NativeTypeName("const uint8_t *")] byte* src_raw, int src_stride_raw, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_bgra, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_bgra, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_NEON([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgb565, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb1555, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb4444, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_RVV([NativeTypeName("const uint8_t *")] byte* src_bgra, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_RVV([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_RVV([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYRow_RVV([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_RVV([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYRow_RVV([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_RVV([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_bgra, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb1555, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_LSX([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_LASX([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToYRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb1555, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_rgb565, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToYRow_LASX([NativeTypeName("const uint8_t *")] byte* src_rgb565, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYRow_LASX([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYRow_LASX([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_LASX([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_LASX([NativeTypeName("const uint8_t *")] byte* src_bgra, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_LASX([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_LSX([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_LASX([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_yj, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYMatrixRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_y, int width, [NativeTypeName("const struct ArgbConstants *")] ArgbConstants* c);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVMatrixRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width, [NativeTypeName("const struct ArgbConstants *")] ArgbConstants* c);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444MatrixRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width, [NativeTypeName("const struct ArgbConstants *")] ArgbConstants* c);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToYRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb565, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToYRow_C([NativeTypeName("const uint8_t *")] byte* src_argb1555, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToYRow_C([NativeTypeName("const uint8_t *")] byte* src_argb4444, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_Any_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_Any_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_Any_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_Any_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_Any_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_Any_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_Any_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToYRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYJRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToYRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToYJRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToYJRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToYRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToYJRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToYJRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToYRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_bgra, int src_stride_bgra, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_abgr, int src_stride_abgr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_rgba, int src_stride_rgba, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_Any_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJ444Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJ444Row_Any_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_Any_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_Any_SVE2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_Any_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_Any_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_Any_SVE2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_Any_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_Any_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_Any_SVE2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_Any_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_Any_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_Any_SVE2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_Any_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_Any_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_Any_SVE2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_Any_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_Any_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_Any_SVE2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_Any_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToUVJRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToUVJRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToUVRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToUVRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToUVRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToUVRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVJRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BGRAToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToUVJRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToUVJRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToUVJRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, int src_stride_rgb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb565, int src_stride_rgb565, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_argb1555, int src_stride_argb1555, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_argb4444, int src_stride_argb4444, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJ444Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJ444Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJ444Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJ444Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUV444Row_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToUVJ444Row_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_AVX2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_NEON([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_LSX([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_LASX([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_C([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVRow_LASX([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVRow_C([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorUVRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorSplitUVRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorSplitUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorSplitUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorSplitUVRow_C([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MirrorRow_16_C([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMirrorRow_AVX2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMirrorRow_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMirrorRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMirrorRow_LSX([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMirrorRow_LASX([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMirrorRow_C([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMirrorRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMirrorRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMirrorRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMirrorRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMirrorRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24MirrorRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24MirrorRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24MirrorRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24MirrorRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24MirrorRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_C([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_RVV([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_C([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_NEON([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_AVX([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_Any_AVX([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_16_C([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint16_t *")] ushort* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_16_NEON([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint16_t *")] ushort* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_16_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint16_t *")] ushort* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_16_SSE2([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint16_t *")] ushort* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_16_Any_SSE2([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint16_t *")] ushort* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_16_AVX([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint16_t *")] ushort* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileRow_16_Any_AVX([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint16_t *")] ushort* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileSplitUVRow_C([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileSplitUVRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileSplitUVRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileSplitUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileSplitUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_tile_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileToYUY2_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("ptrdiff_t")] IntPtr src_y_tile_stride, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_uv_tile_stride, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileToYUY2_SSE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("ptrdiff_t")] IntPtr src_y_tile_stride, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_uv_tile_stride, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileToYUY2_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("ptrdiff_t")] IntPtr src_y_tile_stride, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_uv_tile_stride, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileToYUY2_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("ptrdiff_t")] IntPtr src_y_tile_stride, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_uv_tile_stride, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DetileToYUY2_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("ptrdiff_t")] IntPtr src_y_tile_stride, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_uv_tile_stride, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UnpackMT2T_C([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint16_t *")] ushort* dst, [NativeTypeName("size_t")] UIntPtr size);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UnpackMT2T_NEON([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint16_t *")] ushort* dst, [NativeTypeName("size_t")] UIntPtr size);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_C([NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_AVX512BW([NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_SME([NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_RVV([NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_Any_AVX512BW([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfMergeUVRow_C([NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfMergeUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfMergeUVRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfMergeUVRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRGBRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRGBRow_SSE41([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_rgb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRGBRow_Any_SSE41([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitRGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeRGBRow_C([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeRGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeRGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeRGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeRGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeRGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGBRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGBRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitARGBRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitARGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitARGBRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitARGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGBRow_C([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGBRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_r, [NativeTypeName("const uint8_t *")] byte* src_g, [NativeTypeName("const uint8_t *")] byte* src_b, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGBRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitXRGBRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitXRGBRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitXRGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitXRGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitXRGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitXRGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitXRGBRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitXRGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitXRGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitXRGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_r, [NativeTypeName("uint8_t *")] byte* dst_g, [NativeTypeName("uint8_t *")] byte* dst_b, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR30Row_C([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("uint8_t *")] byte* dst_ar30, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeAR64Row_C([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGB16To8Row_C([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR64Row_C([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGB16To8Row_C([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("uint8_t *")] byte* dst_argb, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR30Row_AVX2([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("uint8_t *")] byte* dst_ar30, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeAR64Row_AVX2([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGB16To8Row_AVX2([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR64Row_AVX2([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGB16To8Row_AVX2([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("uint8_t *")] byte* dst_argb, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR30Row_NEON([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("uint8_t *")] byte* dst_ar30, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR30Row_10_NEON([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("uint8_t *")] byte* dst_ar30, int param4, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeAR64Row_NEON([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGB16To8Row_NEON([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint8_t *")] byte* dst_argb, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR64Row_NEON([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGB16To8Row_NEON([NativeTypeName("const uint16_t *")] ushort* src_r, [NativeTypeName("const uint16_t *")] ushort* src_g, [NativeTypeName("const uint16_t *")] ushort* src_b, [NativeTypeName("uint8_t *")] byte* dst_argb, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR30Row_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* r_buf, [NativeTypeName("const uint16_t *")] ushort* g_buf, [NativeTypeName("const uint16_t *")] ushort* b_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeAR64Row_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* r_buf, [NativeTypeName("const uint16_t *")] ushort* g_buf, [NativeTypeName("const uint16_t *")] ushort* b_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR64Row_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* r_buf, [NativeTypeName("const uint16_t *")] ushort* g_buf, [NativeTypeName("const uint16_t *")] ushort* b_buf, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGB16To8Row_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* r_buf, [NativeTypeName("const uint16_t *")] ushort* g_buf, [NativeTypeName("const uint16_t *")] ushort* b_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGB16To8Row_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* r_buf, [NativeTypeName("const uint16_t *")] ushort* g_buf, [NativeTypeName("const uint16_t *")] ushort* b_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR30Row_Any_NEON([NativeTypeName("const uint16_t *")] ushort* r_buf, [NativeTypeName("const uint16_t *")] ushort* g_buf, [NativeTypeName("const uint16_t *")] ushort* b_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR30Row_10_Any_NEON([NativeTypeName("const uint16_t *")] ushort* r_buf, [NativeTypeName("const uint16_t *")] ushort* g_buf, [NativeTypeName("const uint16_t *")] ushort* b_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeAR64Row_Any_NEON([NativeTypeName("const uint16_t *")] ushort* r_buf, [NativeTypeName("const uint16_t *")] ushort* g_buf, [NativeTypeName("const uint16_t *")] ushort* b_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeARGB16To8Row_Any_NEON([NativeTypeName("const uint16_t *")] ushort* r_buf, [NativeTypeName("const uint16_t *")] ushort* g_buf, [NativeTypeName("const uint16_t *")] ushort* b_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXR64Row_Any_NEON([NativeTypeName("const uint16_t *")] ushort* r_buf, [NativeTypeName("const uint16_t *")] ushort* g_buf, [NativeTypeName("const uint16_t *")] ushort* b_buf, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeXRGB16To8Row_Any_NEON([NativeTypeName("const uint16_t *")] ushort* r_buf, [NativeTypeName("const uint16_t *")] ushort* g_buf, [NativeTypeName("const uint16_t *")] ushort* b_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_16_C([NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint16_t *")] ushort* dst_uv, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_16_AVX2([NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint16_t *")] ushort* dst_uv, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_16_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint16_t *")] ushort* dst_uv, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_16_NEON([NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint16_t *")] ushort* dst_uv, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_16_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint16_t *")] ushort* dst_uv, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MergeUVRow_16_SME([NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint16_t *")] ushort* dst_uv, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_16_C([NativeTypeName("const uint16_t *")] ushort* src_uv, [NativeTypeName("uint16_t *")] ushort* dst_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_16_AVX2([NativeTypeName("const uint16_t *")] ushort* src_uv, [NativeTypeName("uint16_t *")] ushort* dst_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_16_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_uv, [NativeTypeName("uint16_t *")] ushort* dst_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_16_NEON([NativeTypeName("const uint16_t *")] ushort* src_uv, [NativeTypeName("uint16_t *")] ushort* dst_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SplitUVRow_16_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_uv, [NativeTypeName("uint16_t *")] ushort* dst_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int depth, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MultiplyRow_16_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MultiplyRow_16_AVX2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MultiplyRow_16_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MultiplyRow_16_NEON([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MultiplyRow_16_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void MultiplyRow_16_SME([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DivideRow_16_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DivideRow_16_AVX2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DivideRow_16_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DivideRow_16_NEON([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DivideRow_16_SVE2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void DivideRow_16_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To16Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To16Row_SSE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To16Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To16Row_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To16Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To16Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To16Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To16Row_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint16_t *")] ushort* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert16To8Row_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint8_t *")] byte* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert16To8Row_SSSE3([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint8_t *")] byte* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert16To8Row_AVX2([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint8_t *")] byte* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert16To8Row_AVX512BW([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint8_t *")] byte* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert16To8Row_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert16To8Row_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert16To8Row_Any_AVX512BW([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert16To8Row_NEON([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint8_t *")] byte* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert16To8Row_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert16To8Row_SME([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("uint8_t *")] byte* dst_y, int scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To8Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_y, int scale, int bias, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To8Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_y, int scale, int bias, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To8Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int scale, int bias, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To8Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_y, int scale, int bias, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To8Row_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_y, int scale, int bias, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To8Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_y, int scale, int bias, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void Convert8To8Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int scale, int bias, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_AVX([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_AVX512BW([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_ERMS([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_NEON([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_SME([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_RVV([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int count);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_C([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int count);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_Any_AVX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_Any_AVX512BW([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CopyRow_16_C([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, int count);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBCopyAlphaRow_C([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBCopyAlphaRow_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBCopyAlphaRow_AVX2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBCopyAlphaRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBCopyAlphaRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBExtractAlphaRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBExtractAlphaRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBExtractAlphaRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBExtractAlphaRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBExtractAlphaRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBExtractAlphaRow_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_a, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBExtractAlphaRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBExtractAlphaRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBExtractAlphaRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBExtractAlphaRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBCopyYToAlphaRow_C([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBCopyYToAlphaRow_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBCopyYToAlphaRow_AVX2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBCopyYToAlphaRow_RVV([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBCopyYToAlphaRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBCopyYToAlphaRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetRow_C([NativeTypeName("uint8_t *")] byte* dst, [NativeTypeName("uint8_t")] byte v8, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetRow_X86([NativeTypeName("uint8_t *")] byte* dst, [NativeTypeName("uint8_t")] byte v8, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetRow_ERMS([NativeTypeName("uint8_t *")] byte* dst, [NativeTypeName("uint8_t")] byte v8, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetRow_NEON([NativeTypeName("uint8_t *")] byte* dst, [NativeTypeName("uint8_t")] byte v8, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetRow_LSX([NativeTypeName("uint8_t *")] byte* dst, [NativeTypeName("uint8_t")] byte v8, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetRow_Any_X86([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("uint8_t")] byte v32, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetRow_Any_NEON([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("uint8_t")] byte v32, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetRow_Any_LSX([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("uint8_t")] byte v32, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSetRow_C([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("uint32_t")] uint v32, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSetRow_X86([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("uint32_t")] uint v32, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSetRow_NEON([NativeTypeName("uint8_t *")] byte* dst, [NativeTypeName("uint32_t")] uint v32, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSetRow_Any_NEON([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("uint32_t")] uint v32, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSetRow_LSX([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("uint32_t")] uint v32, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSetRow_Any_LSX([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("uint32_t")] uint v32, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShuffleRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* shuffler, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShuffleRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* shuffler, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShuffleRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* shuffler, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShuffleRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* shuffler, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShuffleRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* shuffler, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShuffleRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* shuffler, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShuffleRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShuffleRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShuffleRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShuffleRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShuffleRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToARGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGBARow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_rgba, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGB24Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToARGBRow_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToARGBRow_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_rgb565, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb1555, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb4444, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToARGBRow_LASX([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGBARow_NEON([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_rgba, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGBARow_SVE2([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_rgba, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_LASX([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGBARow_RVV([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_rgba, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGB24Row_NEON([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGB24Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGB24Row_LSX([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGB24Row_RVV([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_rgb565, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_rgb565, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToARGBRow_LASX([NativeTypeName("const uint8_t *")] byte* src_rgb565, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb1555, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_argb1555, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb1555, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb1555, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb4444, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb4444, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToARGBRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb4444, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb24, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGBARow_C([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_rgba, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGB24Row_C([NativeTypeName("const uint8_t *")] byte* src_raw, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_rgb565, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_argb1555, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_argb4444, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR30ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_ar30, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR30ToABGRRow_C([NativeTypeName("const uint8_t *")] byte* src_ar30, [NativeTypeName("uint8_t *")] byte* dst_abgr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR30ToAB30Row_C([NativeTypeName("const uint8_t *")] byte* src_ar30, [NativeTypeName("uint8_t *")] byte* dst_ab30, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToARGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGBARow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGB24Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToARGBRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToARGBRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB24ToARGBRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGBARow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToARGBRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGB24Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RAWToRGB24Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGB565ToARGBRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB1555ToARGBRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGB4444ToARGBRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB1555Row_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB4444Row_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToAR30Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR30Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_AVX2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_AVX2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_AVX512VBMI([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, [NativeTypeName("uint32_t")] uint dither4, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_SSE2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, [NativeTypeName("uint32_t")] uint dither4, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_AVX2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, [NativeTypeName("uint32_t")] uint dither4, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB1555Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB4444Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToAR30Row_AVX2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR30Row_AVX2([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_raw, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_raw, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_SVE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb565, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB1555Row_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb1555, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB4444Row_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb4444, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, [NativeTypeName("uint32_t")] uint dither4, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, [NativeTypeName("uint32_t")] uint dither4, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, [NativeTypeName("uint32_t")] uint dither4, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, [NativeTypeName("uint32_t")] uint dither4, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB1555Row_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB1555Row_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB4444Row_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB4444Row_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_raw, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToABGRRow_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_abgr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToBGRARow_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgba, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGBARow_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToABGRRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_abgr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToBGRARow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_bgra, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGBARow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB1555Row_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB4444Row_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_rgb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToAR30Row_C([NativeTypeName("const uint8_t *")] byte* src_abgr, [NativeTypeName("uint8_t *")] byte* dst_ar30, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR30Row_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_ar30, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR64Row_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAB64Row_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint16_t *")] ushort* dst_ab64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR64ToARGBRow_C([NativeTypeName("const uint16_t *")] ushort* src_ar64, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AB64ToARGBRow_C([NativeTypeName("const uint16_t *")] ushort* src_ab64, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR64ToAB64Row_C([NativeTypeName("const uint16_t *")] ushort* src_ar64, [NativeTypeName("uint16_t *")] ushort* dst_ab64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR64ShuffleRow_C([NativeTypeName("const uint8_t *")] byte* src_ar64, [NativeTypeName("uint8_t *")] byte* dst_ar64, [NativeTypeName("const uint8_t *")] byte* shuffler, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR64Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAB64Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint16_t *")] ushort* dst_ab64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR64ToARGBRow_SSSE3([NativeTypeName("const uint16_t *")] ushort* src_ar64, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AB64ToARGBRow_SSSE3([NativeTypeName("const uint16_t *")] ushort* src_ab64, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR64Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAB64Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint16_t *")] ushort* dst_ab64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR64ToARGBRow_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ar64, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AB64ToARGBRow_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ab64, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR64Row_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAB64Row_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint16_t *")] ushort* dst_ab64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR64ToARGBRow_NEON([NativeTypeName("const uint16_t *")] ushort* src_ar64, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AB64ToARGBRow_NEON([NativeTypeName("const uint16_t *")] ushort* src_ab64, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR64Row_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint16_t *")] ushort* dst_ar64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAB64Row_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint16_t *")] ushort* dst_ab64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR64ToARGBRow_RVV([NativeTypeName("const uint16_t *")] ushort* src_ar64, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AB64ToARGBRow_RVV([NativeTypeName("const uint16_t *")] ushort* src_ab64, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR64ToAB64Row_RVV([NativeTypeName("const uint16_t *")] ushort* src_ar64, [NativeTypeName("uint16_t *")] ushort* dst_ab64, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBAToARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_rgba, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR64Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAB64Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR64ToARGBRow_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AB64ToARGBRow_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR64Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAB64Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR64ToARGBRow_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AB64ToARGBRow_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR64Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAB64Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AR64ToARGBRow_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AB64ToARGBRow_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void J400ToARGBRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void J400ToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void J400ToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void J400ToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void J400ToARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void J400ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void J400ToARGBRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void J400ToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void J400ToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void J400ToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToRGB24Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToAR30Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToAR30Row_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToARGBRow_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToAR30Row_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToARGBRow_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToAR30Row_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToARGBRow_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210AlphaToARGBRow_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410AlphaToARGBRow_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_u, [NativeTypeName("const uint16_t *")] ushort* src_v, [NativeTypeName("const uint16_t *")] ushort* src_a, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444AlphaToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("const uint8_t *")] byte* src_a, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB565Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB24Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToRGB24Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToYUV24Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_yuv24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToARGBRow_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToARGBRow_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToAR30Row_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToAR30Row_C([NativeTypeName("const uint16_t *")] ushort* src_y, [NativeTypeName("const uint16_t *")] ushort* src_uv, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb4444, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb1555, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_AVX512BW([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToRGB24Row_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToRGB24Row_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToAR30Row_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToAR30Row_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToARGBRow_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToAR30Row_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToARGBRow_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToAR30Row_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToARGBRow_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210AlphaToARGBRow_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410AlphaToARGBRow_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToAR30Row_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToARGBRow_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToAR30Row_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToARGBRow_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToAR30Row_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToAR30Row_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToARGBRow_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210AlphaToARGBRow_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410AlphaToARGBRow_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444AlphaToARGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444AlphaToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB24Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToRGB24Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB565Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB24Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToRGB24Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToYUV24Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_yuv24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToYUV24Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_vu, [NativeTypeName("uint8_t *")] byte* dst_yuv24, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB565Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* vu_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* vu_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToARGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* yuy2_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToARGBRow_SSSE3([NativeTypeName("const uint8_t *")] byte* uyvy_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* yuy2_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* uyvy_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToARGBRow_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToARGBRow_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToAR30Row_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToAR30Row_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToARGBRow_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToARGBRow_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToAR30Row_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToAR30Row_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_rgba, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb4444, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb4444, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb1555, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_argb1555, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_SSSE3([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb565, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_rgb24, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_Any_AVX512BW([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToRGB24Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToRGB24Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToAR30Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToAR30Row_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToARGBRow_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToAR30Row_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToARGBRow_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToAR30Row_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToARGBRow_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210AlphaToARGBRow_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410AlphaToARGBRow_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToAR30Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToARGBRow_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToAR30Row_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToARGBRow_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToAR30Row_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToAR30Row_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToARGBRow_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210AlphaToARGBRow_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410AlphaToARGBRow_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444AlphaToARGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444AlphaToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB24Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToRGB24Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB24Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToRGB24Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToYUV24Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToYUV24Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB565Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB565Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToARGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToARGBRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToARGBRow_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToARGBRow_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToAR30Row_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToAR30Row_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToARGBRow_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToARGBRow_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToAR30Row_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToAR30Row_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* rgb_buf, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_SME([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_RVV([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I400ToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBBlendRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBBlendRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBBlendRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBBlendRow_RVV([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBBlendRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BlendPlaneRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src0, [NativeTypeName("const uint8_t *")] byte* src1, [NativeTypeName("const uint8_t *")] byte* alpha, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BlendPlaneRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BlendPlaneRow_AVX2([NativeTypeName("const uint8_t *")] byte* src0, [NativeTypeName("const uint8_t *")] byte* src1, [NativeTypeName("const uint8_t *")] byte* alpha, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BlendPlaneRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BlendPlaneRow_RVV([NativeTypeName("const uint8_t *")] byte* src0, [NativeTypeName("const uint8_t *")] byte* src1, [NativeTypeName("const uint8_t *")] byte* alpha, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void BlendPlaneRow_C([NativeTypeName("const uint8_t *")] byte* src0, [NativeTypeName("const uint8_t *")] byte* src1, [NativeTypeName("const uint8_t *")] byte* alpha, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_SME([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBMultiplyRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAddRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAddRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAddRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAddRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAddRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAddRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAddRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAddRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAddRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAddRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAddRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSubtractRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSubtractRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSubtractRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSubtractRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSubtractRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSubtractRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSubtractRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSubtractRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSubtractRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb0, [NativeTypeName("const uint8_t *")] byte* src_argb1, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSubtractRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSubtractRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB1555Row_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB4444Row_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToAR30Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR30Row_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_Any_AVX512VBMI([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint32_t")] uint param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint32_t")] uint param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB1555Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB4444Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToAR30Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR30Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB1555Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB4444Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint32_t")] uint param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint32_t")] uint param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565DitherRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint32_t")] uint param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB24Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRAWRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToRGB565Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB1555Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB1555Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB4444Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToARGB4444Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToRGB24Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToARGBRow_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToARGBRow_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210ToAR30Row_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410ToAR30Row_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToARGBRow_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I212ToAR30Row_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444AlphaToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I410AlphaToARGBRow_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I210AlphaToARGBRow_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* u_buf, [NativeTypeName("const uint16_t *")] ushort* v_buf, [NativeTypeName("const uint16_t *")] ushort* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToAR30Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB24Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToRGB24Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToYUV24Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB565Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToARGBRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR30Row_NEON([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToAR30Row_NEON([NativeTypeName("const uint8_t *")] byte* src, [NativeTypeName("uint8_t *")] byte* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ABGRToAR30Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBToAR30Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToARGBRow_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToARGBRow_SVE2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToARGBRow_SME([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToARGBRow_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToARGBRow_SVE2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToARGBRow_SME([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToAR30Row_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToAR30Row_SVE2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToAR30Row_SME([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToAR30Row_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToAR30Row_SVE2([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToAR30Row_SME([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToARGBRow_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToARGBRow_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P210ToAR30Row_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void P410ToAR30Row_Any_NEON([NativeTypeName("const uint16_t *")] ushort* y_buf, [NativeTypeName("const uint16_t *")] ushort* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ar30, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I444ToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGBRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGBARow_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422AlphaToARGBRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("const uint8_t *")] byte* a_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB24Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToRGB565Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB4444Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToARGB1555Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToARGBRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB565Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV12ToRGB565Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void NV21ToARGBRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToARGBRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const struct YuvConstants *")] YuvConstants* yuvconstants, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToYRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUVRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_yuy2, int stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToNVUVRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_yuy2, int stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUV422Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToYRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUVRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_yuy2, int stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToNVUVRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_yuy2, int stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUV422Row_SSE2([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_yuy2, int stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToNVUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_yuy2, int stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUV422Row_NEON([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToYRow_LASX([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_yuy2, int src_stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUVRow_LASX([NativeTypeName("const uint8_t *")] byte* src_yuy2, int src_stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUV422Row_LSX([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUV422Row_LASX([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToYRow_C([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_yuy2, int src_stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToNVUVRow_C([NativeTypeName("const uint8_t *")] byte* src_yuy2, int src_stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUV422Row_C([NativeTypeName("const uint8_t *")] byte* src_yuy2, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToYRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUVRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToNVUVRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_yuy2, int stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUV422Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToYRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUVRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToNVUVRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_yuy2, int stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUV422Row_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToNVUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_yuy2, int stride_yuy2, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUV422Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToYRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUVRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUV422Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void YUY2ToUV422Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToYRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUVRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_uyvy, int stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUV422Row_SSE2([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToYRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUVRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_uyvy, int stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUV422Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_uyvy, int stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUV422Row_NEON([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToYRow_LASX([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUVRow_LSX([NativeTypeName("const uint8_t *")] byte* src_uyvy, int src_stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUVRow_LASX([NativeTypeName("const uint8_t *")] byte* src_uyvy, int src_stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUV422Row_LSX([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUV422Row_LASX([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToYRow_C([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_uyvy, int src_stride_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUV422Row_C([NativeTypeName("const uint8_t *")] byte* src_uyvy, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToYRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUVRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUV422Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToYRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUVRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUV422Row_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUV422Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToYRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUVRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUVRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUV422Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void UYVYToUV422Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SwapUVRow_C([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_vu, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SwapUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_vu, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SwapUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SwapUVRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_vu, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SwapUVRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SwapUVRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("uint8_t *")] byte* dst_vu, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SwapUVRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToYRow_C([NativeTypeName("const uint8_t *")] byte* src_ayuv, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToUVRow_C([NativeTypeName("const uint8_t *")] byte* src_ayuv, int src_stride_ayuv, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToVURow_C([NativeTypeName("const uint8_t *")] byte* src_ayuv, int src_stride_ayuv, [NativeTypeName("uint8_t *")] byte* dst_vu, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_ayuv, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToUVRow_NEON([NativeTypeName("const uint8_t *")] byte* src_ayuv, int src_stride_ayuv, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToUVRow_SVE2([NativeTypeName("const uint8_t *")] byte* src_ayuv, int src_stride_ayuv, [NativeTypeName("uint8_t *")] byte* dst_uv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToVURow_NEON([NativeTypeName("const uint8_t *")] byte* src_ayuv, int src_stride_ayuv, [NativeTypeName("uint8_t *")] byte* dst_vu, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToVURow_SVE2([NativeTypeName("const uint8_t *")] byte* src_ayuv, int src_stride_ayuv, [NativeTypeName("uint8_t *")] byte* dst_vu, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToUVRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_vu, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToUVRow_Any_SVE2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_vu, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToVURow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_vu, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void AYUVToVURow_Any_SVE2([NativeTypeName("const uint8_t *")] byte* src_ptr, int src_stride, [NativeTypeName("uint8_t *")] byte* dst_vu, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToYUY2Row_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_frame, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToUYVYRow_C([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_frame, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToYUY2Row_SSE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToUYVYRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uyvy, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToYUY2Row_Any_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToUYVYRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToYUY2Row_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToUYVYRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uyvy, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToYUY2Row_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToUYVYRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToYUY2Row_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToUYVYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uyvy, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToYUY2Row_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToUYVYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToYUY2Row_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToYUY2Row_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_yuy2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToUYVYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uyvy, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToUYVYRow_LASX([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, [NativeTypeName("uint8_t *")] byte* dst_uyvy, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToYUY2Row_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToYUY2Row_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToUYVYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void I422ToUYVYRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* u_buf, [NativeTypeName("const uint8_t *")] byte* v_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAttenuateRow_Any_LASX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBUnattenuateRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBUnattenuateRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBUnattenuateRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBUnattenuateRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBUnattenuateRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBGrayRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBGrayRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBGrayRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBGrayRow_NEON_DotProd([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBGrayRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBGrayRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSepiaRow_C([NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSepiaRow_SSSE3([NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSepiaRow_NEON([NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSepiaRow_NEON_DotProd([NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSepiaRow_LSX([NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBSepiaRow_LASX([NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBColorMatrixRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const int8_t *")] sbyte* matrix_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBColorMatrixRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const int8_t *")] sbyte* matrix_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBColorMatrixRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const int8_t *")] sbyte* matrix_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBColorMatrixRow_NEON_I8MM([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const int8_t *")] sbyte* matrix_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBColorMatrixRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const int8_t *")] sbyte* matrix_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBColorTableRow_C([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* table_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBColorTableRow_X86([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* table_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBColorTableRow_C([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* table_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void RGBColorTableRow_X86([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* table_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBQuantizeRow_C([NativeTypeName("uint8_t *")] byte* dst_argb, int scale, int interval_size, int interval_offset, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBQuantizeRow_SSE2([NativeTypeName("uint8_t *")] byte* dst_argb, int scale, int interval_size, int interval_offset, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBQuantizeRow_NEON([NativeTypeName("uint8_t *")] byte* dst_argb, int scale, int interval_size, int interval_offset, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBQuantizeRow_LSX([NativeTypeName("uint8_t *")] byte* dst_argb, int scale, int interval_size, int interval_offset, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShadeRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width, [NativeTypeName("uint32_t")] uint value);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShadeRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width, [NativeTypeName("uint32_t")] uint value);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShadeRow_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width, [NativeTypeName("uint32_t")] uint value);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShadeRow_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width, [NativeTypeName("uint32_t")] uint value);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBShadeRow_LASX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width, [NativeTypeName("uint32_t")] uint value);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CumulativeSumToAverageRow_SSE2([NativeTypeName("const int32_t *")] int* topleft, [NativeTypeName("const int32_t *")] int* botleft, int width, int area, [NativeTypeName("uint8_t *")] byte* dst, int count);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ComputeCumulativeSumRow_SSE2([NativeTypeName("const uint8_t *")] byte* row, [NativeTypeName("int32_t *")] int* cumsum, [NativeTypeName("const int32_t *")] int* previous_cumsum, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void CumulativeSumToAverageRow_C([NativeTypeName("const int32_t *")] int* tl, [NativeTypeName("const int32_t *")] int* bl, int w, int area, [NativeTypeName("uint8_t *")] byte* dst, int count);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ComputeCumulativeSumRow_C([NativeTypeName("const uint8_t *")] byte* row, [NativeTypeName("int32_t *")] int* cumsum, [NativeTypeName("const int32_t *")] int* previous_cumsum, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAffineRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, int src_argb_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const float *")] float* uv_dudv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBAffineRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, int src_argb_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const float *")] float* src_dudv, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_C([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_SSSE3([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int dst_width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_AVX2([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int dst_width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_NEON([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int dst_width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_SME([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int dst_width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_LSX([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_RVV([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_Any_NEON([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride_ptr, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_Any_SSSE3([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride_ptr, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_Any_AVX2([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride_ptr, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_Any_LSX([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride_ptr, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_16_C([NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_16_NEON([NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_16_Any_NEON([NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_16_SME([NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_16To8_C([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int scale, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_16To8_NEON([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int scale, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_16To8_Any_NEON([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int scale, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_16To8_SME([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int scale, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_16To8_AVX2([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int scale, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void InterpolateRow_16To8_Any_AVX2([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int scale, int width, int source_y_fraction);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelXRow_C([NativeTypeName("const uint8_t *")] byte* src_y0, [NativeTypeName("const uint8_t *")] byte* src_y1, [NativeTypeName("const uint8_t *")] byte* src_y2, [NativeTypeName("uint8_t *")] byte* dst_sobelx, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelXRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_y0, [NativeTypeName("const uint8_t *")] byte* src_y1, [NativeTypeName("const uint8_t *")] byte* src_y2, [NativeTypeName("uint8_t *")] byte* dst_sobelx, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelXRow_NEON([NativeTypeName("const uint8_t *")] byte* src_y0, [NativeTypeName("const uint8_t *")] byte* src_y1, [NativeTypeName("const uint8_t *")] byte* src_y2, [NativeTypeName("uint8_t *")] byte* dst_sobelx, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelYRow_C([NativeTypeName("const uint8_t *")] byte* src_y0, [NativeTypeName("const uint8_t *")] byte* src_y1, [NativeTypeName("uint8_t *")] byte* dst_sobely, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelYRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_y0, [NativeTypeName("const uint8_t *")] byte* src_y1, [NativeTypeName("uint8_t *")] byte* dst_sobely, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_y0, [NativeTypeName("const uint8_t *")] byte* src_y1, [NativeTypeName("uint8_t *")] byte* dst_sobely, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelRow_C([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelRow_NEON([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelRow_LSX([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelToPlaneRow_C([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelToPlaneRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelToPlaneRow_NEON([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelToPlaneRow_LSX([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_y, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelXYRow_C([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelXYRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelXYRow_NEON([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelXYRow_LSX([NativeTypeName("const uint8_t *")] byte* src_sobelx, [NativeTypeName("const uint8_t *")] byte* src_sobely, [NativeTypeName("uint8_t *")] byte* dst_argb, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelToPlaneRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelToPlaneRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelToPlaneRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelXYRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelXYRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SobelXYRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* y_buf, [NativeTypeName("const uint8_t *")] byte* uv_buf, [NativeTypeName("uint8_t *")] byte* dst_ptr, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBPolynomialRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const float *")] float* poly, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBPolynomialRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const float *")] float* poly, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBPolynomialRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const float *")] float* poly, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_C([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_SSE2([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_Any_SSE2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, float param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_AVX2([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, float param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_F16C([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_Any_F16C([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloat1Row_F16C([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloat1Row_Any_F16C([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_NEON([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, float param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_SVE2([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloat1Row_SVE2([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_LSX([NativeTypeName("const uint16_t *")] ushort* src, [NativeTypeName("uint16_t *")] ushort* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void HalfFloatRow_Any_LSX([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, float param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ByteToFloatRow_C([NativeTypeName("const uint8_t *")] byte* src, float* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ByteToFloatRow_NEON([NativeTypeName("const uint8_t *")] byte* src, float* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ByteToFloatRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, float* dst_ptr, float param2, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ConvertFP16ToFP32Row_NEON([NativeTypeName("const uint16_t *")] ushort* src, float* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ConvertFP16ToFP32Column_NEON([NativeTypeName("const uint16_t *")] ushort* src, int src_stride, float* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ConvertFP32ToFP16Row_NEON([NativeTypeName("const float *")] float* src, [NativeTypeName("uint16_t *")] ushort* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBLumaColorTableRow_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width, [NativeTypeName("const uint8_t *")] byte* luma, [NativeTypeName("uint32_t")] uint lumacoeff);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ARGBLumaColorTableRow_SSSE3([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int width, [NativeTypeName("const uint8_t *")] byte* luma, [NativeTypeName("uint32_t")] uint lumacoeff);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern float ScaleMaxSamples_C([NativeTypeName("const float *")] float* src, float* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern float ScaleMaxSamples_NEON([NativeTypeName("const float *")] float* src, float* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern float ScaleSumSamples_C([NativeTypeName("const float *")] float* src, float* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern float ScaleSumSamples_NEON([NativeTypeName("const float *")] float* src, float* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleSamples_C([NativeTypeName("const float *")] float* src, float* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleSamples_NEON([NativeTypeName("const float *")] float* src, float* dst, float scale, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void GaussRow_F32_NEON([NativeTypeName("const float *")] float* src, float* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void GaussRow_F32_C([NativeTypeName("const float *")] float* src, float* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void GaussCol_F32_NEON([NativeTypeName("const float *")] float* src0, [NativeTypeName("const float *")] float* src1, [NativeTypeName("const float *")] float* src2, [NativeTypeName("const float *")] float* src3, [NativeTypeName("const float *")] float* src4, float* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void GaussCol_F32_C([NativeTypeName("const float *")] float* src0, [NativeTypeName("const float *")] float* src1, [NativeTypeName("const float *")] float* src2, [NativeTypeName("const float *")] float* src3, [NativeTypeName("const float *")] float* src4, float* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void GaussRow_C([NativeTypeName("const uint32_t *")] uint* src, [NativeTypeName("uint16_t *")] ushort* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void GaussRow_NEON([NativeTypeName("const uint32_t *")] uint* src, [NativeTypeName("uint16_t *")] ushort* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void GaussCol_C([NativeTypeName("const uint16_t *")] ushort* src0, [NativeTypeName("const uint16_t *")] ushort* src1, [NativeTypeName("const uint16_t *")] ushort* src2, [NativeTypeName("const uint16_t *")] ushort* src3, [NativeTypeName("const uint16_t *")] ushort* src4, [NativeTypeName("uint32_t *")] uint* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void GaussCol_NEON([NativeTypeName("const uint16_t *")] ushort* src0, [NativeTypeName("const uint16_t *")] ushort* src1, [NativeTypeName("const uint16_t *")] ushort* src2, [NativeTypeName("const uint16_t *")] ushort* src3, [NativeTypeName("const uint16_t *")] ushort* src4, [NativeTypeName("uint32_t *")] uint* dst, int width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ClampFloatToZero_SSE2([NativeTypeName("const float *")] float* src_x, float* dst_y, int width);

        [NativeTypeName("#define KUVTOB 0")]
        public const int KUVTOB = 0;

        [NativeTypeName("#define KUVTOG 32")]
        public const int KUVTOG = 32;

        [NativeTypeName("#define KUVTOR 64")]
        public const int KUVTOR = 64;

        [NativeTypeName("#define KYTORGB 96")]
        public const int KYTORGB = 96;

        [NativeTypeName("#define KYBIASTORGB 128")]
        public const int KYBIASTORGB = 128;

        [NativeTypeName("#define IACA_ASM_START \".byte 0x0F, 0x0B\n\"  \\\r\n  \" movl $111, %%ebx\n\" \\\r\n  \".byte 0x64, 0x67, 0x90\n\"")]
        public static ReadOnlySpan<byte> IACA_ASM_START => new byte[] { 0x2E, 0x62, 0x79, 0x74, 0x65, 0x20, 0x30, 0x78, 0x30, 0x46, 0x2C, 0x20, 0x30, 0x78, 0x30, 0x42, 0x0A, 0x20, 0x6D, 0x6F, 0x76, 0x6C, 0x20, 0x24, 0x31, 0x31, 0x31, 0x2C, 0x20, 0x25, 0x25, 0x65, 0x62, 0x78, 0x0A, 0x2E, 0x62, 0x79, 0x74, 0x65, 0x20, 0x30, 0x78, 0x36, 0x34, 0x2C, 0x20, 0x30, 0x78, 0x36, 0x37, 0x2C, 0x20, 0x30, 0x78, 0x39, 0x30, 0x0A, 0x00 };

        [NativeTypeName("#define IACA_ASM_END \" movl $222, %%ebx\n\"      \\\r\n  \".byte 0x64, 0x67, 0x90\n\" \\\r\n  \".byte 0x0F, 0x0B\n\"")]
        public static ReadOnlySpan<byte> IACA_ASM_END => new byte[] { 0x20, 0x6D, 0x6F, 0x76, 0x6C, 0x20, 0x24, 0x32, 0x32, 0x32, 0x2C, 0x20, 0x25, 0x25, 0x65, 0x62, 0x78, 0x0A, 0x2E, 0x62, 0x79, 0x74, 0x65, 0x20, 0x30, 0x78, 0x36, 0x34, 0x2C, 0x20, 0x30, 0x78, 0x36, 0x37, 0x2C, 0x20, 0x30, 0x78, 0x39, 0x30, 0x0A, 0x2E, 0x62, 0x79, 0x74, 0x65, 0x20, 0x30, 0x78, 0x30, 0x46, 0x2C, 0x20, 0x30, 0x78, 0x30, 0x42, 0x0A, 0x00 };

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ScalePlane([NativeTypeName("const uint8_t *")] byte* src, int src_stride, int src_width, int src_height, [NativeTypeName("uint8_t *")] byte* dst, int dst_stride, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ScalePlane_16([NativeTypeName("const uint16_t *")] ushort* src, int src_stride, int src_width, int src_height, [NativeTypeName("uint16_t *")] ushort* dst, int dst_stride, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ScalePlane_12([NativeTypeName("const uint16_t *")] ushort* src, int src_stride, int src_width, int src_height, [NativeTypeName("uint16_t *")] ushort* dst, int dst_stride, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420Scale([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, int src_width, int src_height, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420Scale_16([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, int src_width, int src_height, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I420Scale_12([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, int src_width, int src_height, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444Scale([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, int src_width, int src_height, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444Scale_16([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, int src_width, int src_height, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I444Scale_12([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, int src_width, int src_height, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422Scale([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, int src_width, int src_height, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_u, int dst_stride_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_v, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422Scale_16([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, int src_width, int src_height, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int I422Scale_12([NativeTypeName("const uint16_t *")] ushort* src_y, int src_stride_y, [NativeTypeName("const uint16_t *")] ushort* src_u, int src_stride_u, [NativeTypeName("const uint16_t *")] ushort* src_v, int src_stride_v, int src_width, int src_height, [NativeTypeName("uint16_t *")] ushort* dst_y, int dst_stride_y, [NativeTypeName("uint16_t *")] ushort* dst_u, int dst_stride_u, [NativeTypeName("uint16_t *")] ushort* dst_v, int dst_stride_v, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV12Scale([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, int src_width, int src_height, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int NV24Scale([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, int src_width, int src_height, [NativeTypeName("uint8_t *")] byte* dst_y, int dst_stride_y, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int Scale([NativeTypeName("const uint8_t *")] byte* src_y, [NativeTypeName("const uint8_t *")] byte* src_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_y, int src_stride_u, int src_stride_v, int src_width, int src_height, [NativeTypeName("uint8_t *")] byte* dst_y, [NativeTypeName("uint8_t *")] byte* dst_u, [NativeTypeName("uint8_t *")] byte* dst_v, int dst_stride_y, int dst_stride_u, int dst_stride_v, int dst_width, int dst_height, int interpolate);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void SetUseReferenceImpl(int use);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBScale([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, int src_width, int src_height, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int ARGBScaleClip([NativeTypeName("const uint8_t *")] byte* src_argb, int src_stride_argb, int src_width, int src_height, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, int dst_width, int dst_height, int clip_x, int clip_y, int clip_width, int clip_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int YUVToARGBScaleClip([NativeTypeName("const uint8_t *")] byte* src_y, int src_stride_y, [NativeTypeName("const uint8_t *")] byte* src_u, int src_stride_u, [NativeTypeName("const uint8_t *")] byte* src_v, int src_stride_v, [NativeTypeName("uint32_t")] uint src_fourcc, int src_width, int src_height, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_stride_argb, [NativeTypeName("uint32_t")] uint dst_fourcc, int dst_width, int dst_height, int clip_x, int clip_y, int clip_width, int clip_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScalePlaneVertical(int src_height, int dst_width, int dst_height, int src_stride, int dst_stride, [NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int x, int y, int dy, int bpp, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScalePlaneVertical_16(int src_height, int dst_width, int dst_height, int src_stride, int dst_stride, [NativeTypeName("const uint16_t *")] ushort* src_argb, [NativeTypeName("uint16_t *")] ushort* dst_argb, int x, int y, int dy, int wpp, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScalePlaneVertical_16To8(int src_height, int dst_width, int dst_height, int src_stride, int dst_stride, [NativeTypeName("const uint16_t *")] ushort* src_argb, [NativeTypeName("uint8_t *")] byte* dst_argb, int x, int y, int dy, int wpp, int scale, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScalePlaneDown2_16To8(int src_width, int src_height, int dst_width, int dst_height, int src_stride, int dst_stride, [NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int scale, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("enum FilterMode")]
        public static extern FilterMode ScaleFilterReduce(int src_width, int src_height, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int FixedDiv_C(int num, int div);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int FixedDiv_X86(int num, int div);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int FixedDiv1_C(int num, int div);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int FixedDiv1_X86(int num, int div);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleSlope(int src_width, int src_height, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering, int* x, int* y, int* dx, int* dy);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_16To8_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width, int scale);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_16To8_Odd_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width, int scale);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_16To8_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width, int scale);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_16To8_Odd_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width, int scale);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_Odd_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_16To8_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width, int scale);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_16To8_Odd_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width, int scale);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4Box_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4Box_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_0_Box_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* d, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_0_Box_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* d, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_1_Box_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* d, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_1_Box_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* d, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_Any_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_Any_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_16_Any_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_16_Any_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleCols_C([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleCols_16_C([NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleColsUp2_C([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int param3, int param4);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleColsUp2_16_C([NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, int dst_width, int param3, int param4);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleFilterCols_C([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleFilterCols_16_C([NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleFilterCols64_C([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x32, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleFilterCols64_16_C([NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("const uint16_t *")] ushort* src_ptr, int dst_width, int x32, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_3_Box_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_3_Box_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_2_Box_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_2_Box_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleAddRow_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int src_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleAddRow_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint32_t *")] uint* dst_ptr, int src_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Linear_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Box_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEven_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEvenBox_C([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBCols_C([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBCols64_C([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x32, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBColsUp2_C([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int param3, int param4);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBFilterCols_C([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBFilterCols64_C([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x32, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2_C([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Linear_C([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Box_C([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDownEven_C([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDownEvenBox_C([NativeTypeName("const uint8_t *")] byte* src_uv, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_Any_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_Any_C([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_16_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_16_Any_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_16_Any_C([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVCols_C([NativeTypeName("uint8_t *")] byte* dst_uv, [NativeTypeName("const uint8_t *")] byte* src_uv, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVCols64_C([NativeTypeName("uint8_t *")] byte* dst_uv, [NativeTypeName("const uint8_t *")] byte* src_uv, int dst_width, int x32, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVColsUp2_C([NativeTypeName("uint8_t *")] byte* dst_uv, [NativeTypeName("const uint8_t *")] byte* src_uv, int dst_width, int param3, int param4);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVFilterCols_C([NativeTypeName("uint8_t *")] byte* dst_uv, [NativeTypeName("const uint8_t *")] byte* src_uv, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVFilterCols64_C([NativeTypeName("uint8_t *")] byte* dst_uv, [NativeTypeName("const uint8_t *")] byte* src_uv, int dst_width, int x32, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4Box_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4Box_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_1_Box_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_0_Box_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_3_Box_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_2_Box_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_12_SSSE3([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_12_SSSE3([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_16_SSE2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_16_SSE2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_12_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_12_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_16_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_16_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_12_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_12_Any_SSSE3([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_16_Any_SSE2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_16_Any_SSE2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_12_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_12_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_16_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_16_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_Odd_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_Odd_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4Box_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4Box_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_1_Box_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_0_Box_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_3_Box_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_2_Box_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleAddRow_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int src_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleAddRow_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int src_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleAddRow_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int src_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleAddRow_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int src_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleFilterCols_SSSE3([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleColsUp2_SSE2([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBCols_SSE2([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBFilterCols_SSSE3([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBColsUp2_SSE2([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBFilterCols_NEON([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBCols_NEON([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBFilterCols_Any_NEON([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBCols_Any_NEON([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBFilterCols_RVV([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Linear_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Box_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Linear_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Linear_SME([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Box_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Box_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Linear_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Box_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Linear_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Box_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Linear_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Box_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Linear_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Box_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Linear_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDown2Box_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEven_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEvenBox_SSE2([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEven_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEvenBox_NEON([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEven_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("int32_t")] int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEvenBox_LSX([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEven_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("int32_t")] int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEvenBox_RVV([NativeTypeName("const uint8_t *")] byte* src_argb, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_argb, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEven_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEvenBox_Any_SSE2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEven_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEvenBox_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEven_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("int32_t")] int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBRowDownEvenBox_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Linear_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Box_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Box_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Linear_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Linear_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Box_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Box_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Linear_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Box_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Linear_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Box_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Box_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Linear_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown2Box_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDownEven_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDownEvenBox_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDownEven_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDownEvenBox_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDown4_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("int32_t")] int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDownEven_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("int32_t")] int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDownEven_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDownEvenBox_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDownEven_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowDownEvenBox_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, int src_stepx, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_Any_SSSE3([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_Any_AVX2([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_16_SSE41([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_16_SSE41([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_16_Any_SSE41([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_16_Any_SSE41([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_16_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_16_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_16_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_16_Any_AVX2([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_16_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_16_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Linear_16_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleUVRowUp2_Bilinear_16_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_16_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_16_SME([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_16_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_16_SME([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_SME([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_16_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_16_SME([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4Box_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_0_Box_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_1_Box_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_3_Box_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_2_Box_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_Odd_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4Box_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_0_Box_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_1_Box_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_3_Box_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_2_Box_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_12_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_12_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_16_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_16_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_12_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_12_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_16_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_16_Any_NEON([NativeTypeName("const uint16_t *")] ushort* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint16_t *")] ushort* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleAddRow_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int src_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleAddRow_Any_NEON([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int src_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleFilterCols_NEON([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleFilterCols_Any_NEON([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4Box_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_2_Box_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_3_Box_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleAddRow_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int src_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleFilterCols_LSX([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBFilterCols_LSX([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBCols_LSX([NativeTypeName("uint8_t *")] byte* dst_argb, [NativeTypeName("const uint8_t *")] byte* src_argb, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_0_Box_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* d, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_1_Box_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* d, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4Box_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_2_Box_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_3_Box_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleAddRow_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int src_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleFilterCols_Any_LSX([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBCols_Any_LSX([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleARGBFilterCols_Any_LSX([NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("const uint8_t *")] byte* src_ptr, int dst_width, int x, int dx);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_0_Box_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_1_Box_Any_LSX([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleAddRow_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint16_t *")] ushort* dst_ptr, int src_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Linear_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown2Box_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown4Box_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_0_Box_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown34_1_Box_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_3_Box_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowDown38_2_Box_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Linear_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("uint8_t *")] byte* dst_ptr, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void ScaleRowUp2_Bilinear_RVV([NativeTypeName("const uint8_t *")] byte* src_ptr, [NativeTypeName("ptrdiff_t")] IntPtr src_stride, [NativeTypeName("uint8_t *")] byte* dst_ptr, [NativeTypeName("ptrdiff_t")] IntPtr dst_stride, int dst_width);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int UVScale([NativeTypeName("const uint8_t *")] byte* src_uv, int src_stride_uv, int src_width, int src_height, [NativeTypeName("uint8_t *")] byte* dst_uv, int dst_stride_uv, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int UVScale_16([NativeTypeName("const uint16_t *")] ushort* src_uv, int src_stride_uv, int src_width, int src_height, [NativeTypeName("uint16_t *")] ushort* dst_uv, int dst_stride_uv, int dst_width, int dst_height, [NativeTypeName("enum FilterMode")] FilterMode filtering);

        [NativeTypeName("#define LIBYUV_VERSION 1922")]
        public const int LIBYUV_VERSION = 1922;

        [DllImport("libyuv", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("uint32_t")]
        public static extern uint CanonicalFourCC([NativeTypeName("uint32_t")] uint fourcc);
    }
}
