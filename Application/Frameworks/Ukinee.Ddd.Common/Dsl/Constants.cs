using Ukinee.Dsl.Core.Diagnostics;

namespace Ukinee.Ddd.Common.Dsl;

public static class DddConstants
{
    public const int TransactionDecoratorsOrderByWeight = 1000;
}

public static class DslConstants
{
    public static class Core
    {
        public static class Dsl
        {
            public const string ModuleFeature = "Core.Modules";
            public const string EntityFeature = "Core.Entity";

            public static class Diagnostics
            {
                public const string DuplicateDecoratorsDiagnostic = ServiceDiagnosticsCodes.DuplicateDecoratorsDiagnostic;
                public const string DuplicateOrderByDecoratorsDiagnostic = ServiceDiagnosticsCodes.DuplicateOrderByDecoratorsDiagnostic;
                public const string DuplicateServices = ServiceDiagnosticsCodes.DuplicateServices;
                public const string HangingDecoratorDiagnostic = ServiceDiagnosticsCodes.HangingDecoratorDiagnostic;
                public const string IgnoredInterfacesRegisteredDiagnostic = ServiceDiagnosticsCodes.IgnoredInterfacesRegisteredDiagnostic;

                public const string MultipleSourcesOfTruthAreNotSupported = "SOT0001";
                public const string NoSourceOfTruthRegistered = "SOT0002";
            }
        }

        public static class Storage
        {
            //Method Names
            public const string InMemoryStoreContext = "InMemoryStoreContext";
            public const string SoftDeletionDatabaseStorageContext = "SoftDeletionDatabaseStorageContext";
            public const string HardDeletionDatabaseStorageContext = "HardDeletionDatabaseStorageContext";

            public static class Authorization
            {
                public const string Feature = "Core.Storage.Extensions.Auth";
            }

            public static class Database
            {
                public const string Feature = "Core.Storage.Database";
                public const string TaggedDatabaseFeature = "Core.Storage.Database.TaggedDatabaseContext";

                public const string SyncCursor = "Core.Storage.Database.Extensions.Versioning.SyncCursor";
                public const string Versions = "Core.Storage.Database.Extensions.Versioning.Database.VersionFeatures";
            }

            public static class InMemory
            {
                public const string Feature = "Core.Storage.InMemory";
            }

            public static class Ddd
            {
                //ServiceFeatureAggregateNode Keys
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

                public static class Diagnostics
                {
                    public const string MissingDatabaseConfigurationDiagnostic = "DB0001";
                }
            }

            public static class ApiServer
            {
                public const string Feature = "Core.Storage.Extensions.ApiServer";

                public static class Diagnostics
                {
                    public const string CustomEndpointAuthDiagnostic = "APIAUTH0001";

                    public const string DuplicateEndpointsDiagnostic = "APISERV0001";
                    public const string EndpointsWithMissingDddFeatures = "APISERV0002";
                    public const string MissingDddDefinitionSiblingForApiServer = "APISERV0003";
                }
            }

            public static class SignalR
            {
                public const string Feature = "Core.Storage.Extensions.SignalRNotificationServer";
                public const string SignalRNotificationServer = "SignalRNotificationServer";

                //ServiceFeatureAggregateNode Keys
                public const string GroupResolver = "Core.Storage.Extensions.SignalRNotificationServer.GroupResolver";
                public const string SubscriptionRequestHandler = "Core.Storage.Extensions.SignalRNotificationServer.SubscriptionRequestHandler";
                public const string Sink = "Core.Storage.Extensions.SignalRNotificationServer.Sink";
                public const string DomainEventToSinkAdapters = "Core.Storage.Extensions.SignalRNotificationServer.DomainEventToSinkAdapters";

                public static string SubscriptionRequestFeature<TPayload>() =>
                    $"{SubscriptionRequestHandler}.{typeof(TPayload).Name}";
            }

            public static class Hints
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
        }

        public static class Transport
        {
            public const string ApiFeature = "Core.Transport.Api";

            //Method Names
            public const string ApiTransportContext = "ApiTransportContext";

            //ServiceFeatureAggregateNode Keys
            public const string MapService = "Core.Transport.Api.MapService";

            public static class Diagnostics
            {
                public const string MissingApiConfigurationDiagnostic = "APICLI0001";
            }

            public static class SignalR
            {
                //Method Names
                public const string SignalRNotificationClient = "SignalRNotificationClient";
            }
        }
    }

    public static class Extensions
    {
        public static class Versioning
        {
            public const string Feature = "Extensions.Storage.Versioning";

            public static string VersioningFeature<TEntity, TTombstone>() =>
                $"{Feature}.{typeof(TEntity).Name}.{typeof(TTombstone).Name}";
        }

        public static class Synchronization
        {
            public static class Client
            {
                public const string Feature = "Extensions.Synchronization.Client";

                //Method Names
                public const string RegisterAsSynchronizationLeaf = "RegisterAsSynchronizationLeaf";
                public const string AddLeafSynchronizationExecutor = "AddLeafSynchronizationExecutor";
                public const string RegisterSynchronizationNotificationSource = "RegisterSynchronizationNotificationSource";

                //ServiceFeatureAggregateNode Keys
                public const string Services = "Synchronization.Services";

                public static class Diagnostics
                {
                    public const string SynchronizationDeclaredWithInvalidStorageOrTransportCountDiagnostic = "SYNCCLI0001";
                    public const string SynchronizationDeclaredWithoutExecutorDiagnostic = "SYNCCLI0002";
                    public const string SynchronizationDeclaredWithoutNotificationSourceDiagnostic = "SYNCCLI0004";
                    public const string SynchronizationDeclaredWithoutSyncTargetDiagnostic = "SYNCCLI0005";
                }
            }

            public static class Server
            {
                public const string Feature = "Extensions.Synchronization.Server";

                //Method Names
                public const string AsSynchronizationSourceOfTruth = "AsSynchronizationSourceOfTruth";
                public const string WithImmediateVersionedSink = "WithImmediateVersionedSink";
                public const string AddSynchronizationProviderForLeaves = "AddSynchronizationProviderForLeaves";
                public const string AddReplicationSource = "AddReplicationSource";

                public static class Diagnostics
                {
                    public const string NoClientSyncNotificationSource = "SYNCSERV001";
                    public const string SyncConsumerWithoutSyncDataReader = "SYNCSERV002";
                    public const string SyncDataReaderWithoutConsumers = "SYNCSERV003";
                }

                public static class Hints
                {
                    public static string MissingReplicationSource() =>
                        $"Replication and Synchronization api methods supported only by DatabaseStorageModule with .{AsSynchronizationSourceOfTruth}() called on it";
                }
            }
        }
    }
}
