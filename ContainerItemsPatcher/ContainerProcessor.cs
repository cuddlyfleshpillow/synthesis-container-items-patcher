using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins.Cache;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Synthesis;
using Noggog;

namespace ContainerItemsPatcher;

public static class ContainerProcessor
{
    public static void Process(IPatcherState<ISkyrimMod, ISkyrimModGetter> state,
        IModContext<ISkyrimMod, ISkyrimModGetter, IContainer, IContainerGetter> winningContainerContext)
    {
        var _losingContainers = state.LinkCache
            .ResolveAllContexts<IContainer, IContainerGetter>(winningContainerContext.Record.FormKey)
            .ToList();
        
        var losingContainers =     _losingContainers.ExcludeVanillaPlugins()
            .ExcludePlugins(winningContainerContext.ModKey.FileName.String)
            .ConvertAll((context) => context.Record);

        if (losingContainers.Count == 0)
        {
            Console.WriteLine($"Skipping: {winningContainerContext.ModKey.FileName} - no other mods are overwritten.");
            return;
        }
        
        Console.WriteLine($"Processing: {winningContainerContext.ModKey.FileName} - Form: {winningContainerContext.Record.FormKey.IDString()}");

        state.PatchMod.Containers
            .GetOrAddAsOverride(winningContainerContext.Record)
            .UpdateWithMissingItems(losingContainers);
    }

    private static void UpdateWithMissingItems(
        this IContainer winningContainer,
        List<IContainerGetter> losingContainers)
    {
        losingContainers.ForEach(losingContainer =>
        {
            losingContainer.Items?.ForEach(losingContainerEntry =>
            {
                var losingContainerItem = losingContainerEntry.Item.Item;
                var alreadyContainsItem = winningContainer.Items
                    ?.Exists((winningContainerEntry) => winningContainerEntry.Item.Item.FormKey == losingContainerItem.FormKey)
                    ?? false;

                if (alreadyContainsItem)
                {
                    return;
                }
                
                winningContainer.Items ??= [];
                winningContainer.Items.Add(losingContainerEntry.DeepCopy());
            });
        });
    }
}