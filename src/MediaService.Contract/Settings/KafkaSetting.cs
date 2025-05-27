namespace MediaService.Contract.Settings;

public class KafkaSetting
{
    public const string SectionName = "KafkaSetting";
    public string BootstrapServer { get; init; } = default!;
    public string SaslUsername { get; init; } = default!;

    public string SaslPassword { get; init; } = default!;

}