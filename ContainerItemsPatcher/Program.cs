using Mutagen.Bethesda;
using Mutagen.Bethesda.Synthesis;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace ContainerItemsPatcher;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        return await SynthesisPipeline.Instance
            .AddPatch<ISkyrimMod, ISkyrimModGetter>(RunPatch)
            .SetTypicalOpen(GameRelease.SkyrimSE, "ContainerItemPatch.esp")
            .Run(args);
    }

    public static void RunPatch(IPatcherState<ISkyrimMod, ISkyrimModGetter> state)
    {
        state.LoadOrder.PriorityOrder
            .Container()
            .WinningContextOverrides()
            .ToList()
            .ExcludeVanillaPlugins()
            .AsParallel()
            .ForEach((container) =>
            {
                ContainerProcessor.Process(state, container);
            });
    }
}