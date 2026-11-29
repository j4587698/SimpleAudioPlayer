namespace SimpleAudioPlayer;

public static class AudioEqualizer
{
    private static readonly float[] CenterFrequencies =
    [
        31.25f, 62.5f, 125f, 250f, 500f, 1000f, 2000f, 4000f, 8000f, 16000f
    ];

    public const int BandCount = 10;
    public const float MinimumGainDb = -12f;
    public const float MaximumGainDb = 12f;

    public static ReadOnlySpan<float> CenterFrequenciesHz => CenterFrequencies;
}
