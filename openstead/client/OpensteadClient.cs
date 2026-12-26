namespace Openstead;

/// <summary>Creates a client for an Openstead project.</summary>
public static class OpensteadClient
{
    /// <summary>Creates a client using the project URL and publishable key from Studio.</summary>
    public static Supabase.Client Create(
        string projectUrl,
        string publishableKey,
        Supabase.SupabaseOptions? options = null) =>
        new Supabase.Client(projectUrl, publishableKey, options);
}
