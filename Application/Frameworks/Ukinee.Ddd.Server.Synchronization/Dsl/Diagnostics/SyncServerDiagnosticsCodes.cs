namespace Ukinee.Ddd.Server.Synchronization.Dsl.Diagnostics;

public static class SyncServerDiagnosticsCodes
{
    public const string NoClientSyncNotificationSource = "SYNCSERV001";
    public const string SyncConsumerWithoutSyncDataReader = "SYNCSERV002";
    public const string SyncDataReaderWithoutConsumers = "SYNCSERV003";
}
