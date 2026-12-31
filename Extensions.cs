using System;
using SPTushonka.Reflection.Il2Cpp;

namespace AutoDeposit;

public static class Extensions
{
    public static Il2CppSystem.Enum ToIl2CppEnum<T>(this T value) where T : unmanaged, Enum
    {
        return value.BoxIl2Cpp().Cast<Il2CppSystem.Enum>();
    }
}
