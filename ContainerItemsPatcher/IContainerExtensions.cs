using Mutagen.Bethesda.Plugins.Cache;
using Mutagen.Bethesda.Skyrim;

namespace ContainerItemsPatcher;

public static class IContainerExtensions
{
    public static List<IModContext<ISkyrimMod, ISkyrimModGetter, IContainer, IContainerGetter>>
        ExcludePlugins(
            this List<IModContext<ISkyrimMod, ISkyrimModGetter, IContainer, IContainerGetter>> container,
            params string[] exclusionFileNames
        )
    {
        return container.FindAll((context) =>
            !exclusionFileNames.Contains(context.ModKey.FileName.String)
        );
    }

    public static List<IModContext<ISkyrimMod, ISkyrimModGetter, IContainer, IContainerGetter>>
        ExcludeVanillaPlugins(
            this List<IModContext<ISkyrimMod, ISkyrimModGetter, IContainer, IContainerGetter>> container
        )
    {
        return container.ExcludePlugins(
            PluginFileNames.Skyrim,
            PluginFileNames.Update,
            PluginFileNames.HearthFires,
            PluginFileNames.Dawnguard,
            PluginFileNames.Dragonborn
        );
    }
}