using System.Reflection;

[assembly: AssemblyVersion(ReleaseVersion.Windows)]
[assembly: AssemblyFileVersion(ReleaseVersion.Windows)]
[assembly: AssemblyInformationalVersion(ReleaseVersion.Label)]

internal static class ReleaseVersion {
    internal const string Number = "0.1";
    internal const string Label = "v" + Number;
    internal const string Windows = Number + ".0.0";
}
