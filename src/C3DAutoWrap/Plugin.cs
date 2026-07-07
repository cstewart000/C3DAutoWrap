using Autodesk.AutoCAD.Runtime;
using C3DAutoWrap.Config;
using C3DAutoWrap.Utils;

[assembly: ExtensionApplication(typeof(C3DAutoWrap.Plugin))]

namespace C3DAutoWrap
{
    public sealed class Plugin : IExtensionApplication
    {
        internal static PluginConfig Config { get; private set; }

        public void Initialize()
        {
            Config = PluginConfig.Load();
            Logger.Info("Civil3D AutoBatter Wrap loaded.");
        }

        public void Terminate()
        {
            Logger.Info("Civil3D AutoBatter Wrap unloaded.");
        }
    }
}
