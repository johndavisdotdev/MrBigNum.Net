#if defined(_WIN32)
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif

EXPORT int mrbignum_smoke_add(int left, int right)
{
    return left + right;
}