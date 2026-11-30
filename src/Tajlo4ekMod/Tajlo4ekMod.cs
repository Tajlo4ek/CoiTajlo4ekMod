using Mafi;
using Mafi.Base;
using Mafi.Collections;
using Mafi.Core;
using Mafi.Core.Factory.Machines;
using Mafi.Core.Game;
using Mafi.Core.Mods;
using Mafi.Core.Prototypes;
using Tajlo4ekMod.fastStacker;
using Tajlo4ekMod.train;
using Tajlo4ekMod.voidMashines;


namespace Tajlo4ekMod;

public sealed class Tajlo4ekMod : IMod
{
    public bool IsUiOnly = false;

    bool IMod.IsUiOnly => false;

    Option<IConfig> IMod.ModConfig => Option<IConfig>.None;

    public ModManifest Manifest => _manifest;
    private readonly ModManifest _manifest;

    public ModJsonConfig JsonConfig => new(this);

    public Tajlo4ekMod(ModManifest Manifest)
    {
        this._manifest = Manifest;
    }

    public void RegisterDependencies(DependencyResolverBuilder depBuilder, ProtosDb protosDb, bool gameWasLoaded)
    {
    }

    public void EarlyInit(DependencyResolver resolver)
    {
    }

    public void Initialize(DependencyResolver resolver, bool gameWasLoaded)
    {
    }

    public void RegisterPrototypes(ProtoRegistrator registrator)
    {
        Logger.Log("RegisterPrototypes");

        registrator.RegisterData<VoidGeneratorRegistrator>();
        registrator.RegisterData<TrainRegistrator>();
        registrator.RegisterData<FastStacker>();        

        if (registrator.PrototypesDb.TryGetProto(Ids.Machines.AssemblyElectrifiedT2, out MachineProto obj))
        {
            Logger.Log("proto find");
            registrator.RecipeProtoBuilder
            .Start(recipeId: Ids.Recipes.CreateId(""))
            .AddInput(200, Ids.Products.Graphite)
            .AddOutput(2, Ids.Products.Graphite)
            .BuildAndAdd()
            .BindTo(obj, 20.Seconds());
        }
        else
        {
            Logger.Log("fail find proto");
        }
    }

    public void MigrateJsonConfig(VersionSlim savedVersion, Dict<string, object> savedValues)
    {

    }

    public void Dispose()
    {

    }

}