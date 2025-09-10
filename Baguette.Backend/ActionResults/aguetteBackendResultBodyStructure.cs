namespace Baguette.Backend.ActionResults;

internal class BaguetteBackendResultBodyStructure
{
    public string[] Messages { get; set; }
    public object Result { get; set; }
}

internal class BaguetteBackendMessageResponseStructure
{
    public string[] Messages { get; set; }
}

internal class BaguetteBackendInvalidClientResponseStructure
{
    public string AppUrl { get; set; }
    public string[] Messages { get; set; }
}
