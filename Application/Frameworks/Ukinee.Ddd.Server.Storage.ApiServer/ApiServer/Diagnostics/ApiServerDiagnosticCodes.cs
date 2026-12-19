namespace Ukinee.Ddd.Server.Storage.ApiServer.Diagnostics;

public static class ApiServerDiagnosticCodes
{
    public const string DuplicateEndpointsDiagnostic = "APISERV0001";
    public const string EndpointsWithMissingDddFeatures = "APISERV0002";
    public const string MissingDddDefinitionSiblingForApiServer = "APISERV0003";
}
