using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Entities;
using Ukinee.Ddd.Common.UseCases;
using Ukinee.Ddd.Common.UseCases.Contracts;
using Ukinee.Ddd.Common.UseCaseServices.Contracts;
using Ukinee.Dsl.Core.Declarations;
using Ukinee.Dsl.Core.Extensions;
using Ukinee.Dsl.Core.ServiceDefinitions;

namespace Ukinee.Ddd.Common.Dsl;

public static class DddHints
{
    /// <summary>
    /// from LocalStorageDddBuilder
    /// </summary>
    public static class ApiToDdd
    {
        public const string AddCreateFeature = "AddCreateFeature";
        public const string AddEnsureExistsFeature = "AddEnsureExistsFeature";
        public const string AddUpdateFeature = "AddUpdateFeature";

        public static string Read() =>
            "Call any variation of .Ddd.Register(...)";

        public static string CreatorFeature<TPayload>() =>
            $"Call `.{AddCreateFeature}<{typeof(TPayload).Name}, TFactory>()` inside .Ddd.Register(...)";

        public static string EnsureExistsFeature<TPayload>() =>
            $"Call both `.{AddEnsureExistsFeature}<{typeof(TPayload).Name}>()` and .{AddCreateFeature}<{typeof(TPayload).Name}, TFactory>()` inside .Ddd.Register(...)";

        public static string PayloadUpdateFeature<TPayload>() =>
            $"Call `.{AddUpdateFeature}<{typeof(TPayload).Name}, TFactory>()` inside .Ddd.Register(...)";

        public static string Delete() =>
            "Call variation of .Ddd.Register(...) that supports deletion";
    }

    public static class Storage
    {
        public const string InMemoryStoreContext = "InMemoryStoreContext";
        public const string SoftDeletionDatabaseStorageContext = "SoftDeletionDatabaseStorageContext";
        public const string HardDeletionDatabaseStorageContext = "HardDeletionDatabaseStorageContext";
    }

    public static class Transport
    {
        public const string ApiTransportContext = "ApiTransportContext";
    }

    public static class SignalR
    {
        public const string SignalRNotificationClient = "SignalRNotificationClient";
    }

    public static class Replication
    {
        public const string AsSynchronizationSourceOfTruth = "AsSynchronizationSourceOfTruth";
        public const string WithImmediateVersionedSink = "WithImmediateVersionedSink";
        public const string AddSynchronizationProviderForLeaves = "AddSynchronizationProviderForLeaves";
        public const string AddReplicationSource = "AddReplicationSource";

        public const string RegisterAsSynchronizationLeaf = "RegisterAsSynchronizationLeaf";
        public const string AddLeafSynchronizationExecutor = "AddLeafSynchronizationExecutor";
        public const string RegisterSynchronizationNotificationSource = "RegisterSynchronizationNotificationSource";

        public static string MissingReplicationSource() =>
            $"Replication and Synchronization api methods supported only by DatabaseStorageModule with .{AsSynchronizationSourceOfTruth}() called on it";
    }
}

public static class DddConstants
{
    public const int TransactionDecoratorsOrderByWeight = 1000;

    public const string Repository = "Core.Ddd.Repository";
    public const string EntityRemover = "Core.Ddd.EntityRemover";

    public const string Reader = "Core.Ddd.Reader";

    public const string PayloadEntityUpdaters = "Core.Ddd.PayloadEntityUpdaters";
    public const string EnsureExists = "Core.Ddd.EnsureExists";
    public const string EntityCreator = "Core.Ddd.EntityCreator";

    public static string CreatorFeature<TPayload>() =>
        $"{EntityCreator}.{typeof(TPayload).Name}";

    public static string EnsureExistsFeature<TPayload>() =>
        $"{EnsureExists}.{typeof(TPayload).Name}";

    public static string PayloadUpdateFeature<TPayload>() =>
        $"{PayloadEntityUpdaters}.{typeof(TPayload).Name}";

    public static bool IsFeatureOf(string feature, string prefix) =>
        feature.StartsWith(prefix);

    public class Versioning
    {
        public const string VersioningPrefix = "Extensions.Versioning";

        public static string VersioningFeature<TEntity, TTombstone>() =>
            $"{VersioningPrefix}.{typeof(TEntity).Name}.{typeof(TTombstone).Name}";
    }

    public class SignalRNotificationServer
    {
        public const string GroupResolver = "Extensions.SignalRNotificationServer.GroupResolver";
        public const string SubscriptionRequestHandler = "Extensions.SignalRNotificationServer.SubscriptionRequestHandler";
        public const string Sink = "Extensions.SignalRNotificationServer.Sink";
        public const string DomainEventToSinkAdapters = "Extensions.SignalRNotificationServer.DomainEventToSinkAdapters";

        public static string SubscriptionRequestFeature<TPayload>() =>
            $"{SubscriptionRequestHandler}.{typeof(TPayload).Name}";
    }

    public class Api
    {
        public const string MapService = "Transport.Api.MapService";
    }

    public class Synchronization
    {
        public const string Services = "Synchronization.Services";
    }
}

public abstract class DddBuilder<TTag, TIdentifier, TEntity>
where TEntity : class, IEntity<TIdentifier>
where TIdentifier : struct, IEquatable<TIdentifier>
{
    public DddBuilder(
        IEntityModuleNode moduleNode,
        DddDefinition<TIdentifier, TEntity> featureAggregate,
        bool throwOnTransaction,
        ServiceLifetime serviceLifetime
    )
    {
        ModuleNode = moduleNode;
        FeatureAggregate = featureAggregate;
        ThrowOnTransaction = throwOnTransaction;
        ServiceLifetime = serviceLifetime;
    }

    public ServiceLifetime ServiceLifetime { get; }
    public IEntityModuleNode ModuleNode { get; }
    public DddDefinition<TIdentifier, TEntity> FeatureAggregate { get; }
    public bool ThrowOnTransaction { get; }

    protected void AddEntityCreateFeature<TInterface, TImplementation, TPayload>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TInterface : class, IEntityCreator<TEntity, TPayload>
    where TImplementation : class, TInterface
    {
        methodName ??= nameof(AddEntityCreateFeature);
        var key = DddConstants.CreatorFeature<TPayload>();
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var declarationContext = new DeclarationContext(declarationPlace, null);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        definition.AddService<TImplementation, TInterface>(declarationContext, ServiceLifetime);

        var sotDefinition = ModuleNode.EditServiceFeatureAggregate.GetOrCreate(key, declarationContext);

        sotDefinition.AddServiceReference<TInterface, IEntityCreator<TEntity, TPayload>>(
            declarationContext,
            ServiceLifetime
        );

        sotDefinition.AddService<CreateEntityUseCase<TEntity, TPayload>, ICreateEntityUseCase<TEntity, TPayload>>(
            declarationContext,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition.Decorate<TransactionCreateEntityUseCaseDecorator<TTag, TEntity, TPayload>, ICreateEntityUseCase<TEntity, TPayload>>(
                declarationContext,
                DddConstants.TransactionDecoratorsOrderByWeight
            );

        extensions?.Invoke(definition);
    }

    protected void AddPayloadEntityUpdateFeature<TInterface, TImplementation, TPayload>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TInterface : class, IEntityPayloadUpdater<TIdentifier, TEntity, TPayload>
    where TImplementation : class, TInterface
    {
        methodName ??= nameof(AddPayloadEntityUpdateFeature);
        var key = DddConstants.PayloadUpdateFeature<TPayload>();
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var declarationContext = new DeclarationContext(declarationPlace, null);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        definition.AddService<TImplementation, TInterface>(declarationContext, ServiceLifetime);

        var sotDefinition = ModuleNode.EditServiceFeatureAggregate.GetOrCreate(key, declarationContext);

        sotDefinition.AddServiceReference<TInterface, IEntityPayloadUpdater<TIdentifier, TEntity, TPayload>>(
            declarationContext,
            ServiceLifetime
        );

        sotDefinition.AddService<UpdateEntityUseCase<TIdentifier, TEntity, TPayload>, IUpdateEntityUseCase<TIdentifier, TEntity, TPayload>>(
            declarationContext,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition.Decorate<TransactionUpdateEntityUseCaseDecorator<TTag, TIdentifier, TEntity, TPayload>, IUpdateEntityUseCase<TIdentifier, TEntity, TPayload>>(
                declarationContext,
                DddConstants.TransactionDecoratorsOrderByWeight
            );

        extensions?.Invoke(definition);
    }

    protected void OverwriteEntityRemover<TInterface, TImplementation>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TInterface : class, IEntityRemover<TIdentifier, TEntity>
    where TImplementation : class, TInterface
    {
        methodName ??= nameof(OverwriteEntityRemover);
        var key = DddConstants.EntityRemover;
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var declarationContext = new DeclarationContext(declarationPlace, null);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        definition.AddService<TImplementation, TInterface>(declarationContext, ServiceLifetime);

        var sotDefinition = ModuleNode.EditServiceFeatureAggregate.GetOrCreate(key, declarationContext);

        sotDefinition.AddServiceReference<TInterface, IEntityRemover<TIdentifier, TEntity>>(
            declarationContext,
            ServiceLifetime
        );

        sotDefinition.AddService<RemoveEntityUseCase<TIdentifier, TEntity>, IRemoveEntityUseCase<TIdentifier, TEntity>>(
            declarationContext,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition.Decorate<TransactionRemoveEntityUseCaseDecorator<TTag, TIdentifier, TEntity>, IRemoveEntityUseCase<TIdentifier, TEntity>>(
                declarationContext,
                DddConstants.TransactionDecoratorsOrderByWeight
            );

        extensions?.Invoke(definition);
    }

    protected void AddEnsureExistsFeature<TInterface, TImplementation, TCreatePayload>(
        Action<ServiceFeatureDefinition>? extensions = null,
        string? methodName = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0
    )
    where TInterface : class, IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>
    where TImplementation : class, TInterface
    {
        methodName ??= nameof(AddEnsureExistsFeature);
        var key = DddConstants.EnsureExistsFeature<TCreatePayload>();
        var declarationPlace = new DeclarationPlace(methodName, filePath, lineNumber);
        var declarationContext = new DeclarationContext(declarationPlace, null);

        var definition = FeatureAggregate.GetOrCreate(key, declarationContext);

        definition.AddService<TImplementation, TInterface>(declarationContext, ServiceLifetime);

        var sotDefinition = ModuleNode.EditServiceFeatureAggregate.GetOrCreate(key, declarationContext);

        sotDefinition.AddServiceReference<TImplementation, IEntityEnsureExistsCreator<TIdentifier, TEntity, TCreatePayload>>(
            declarationContext,
            ServiceLifetime
        );

        sotDefinition.AddService<EnsureExistsEntityUseCase<TIdentifier, TEntity, TCreatePayload>, IEnsureExistsEntityUseCase<TIdentifier, TEntity, TCreatePayload>>(
            declarationContext,
            ServiceLifetime
        );

        if (!ThrowOnTransaction)
            sotDefinition
                .Decorate<TransactionEnsureExistsEntityUseCaseDecorator<TTag, TIdentifier, TEntity, TCreatePayload>,
                    IEnsureExistsEntityUseCase<TIdentifier, TEntity, TCreatePayload>>(
                    declarationContext,
                    DddConstants.TransactionDecoratorsOrderByWeight
                );

        extensions?.Invoke(definition);
    }
}
