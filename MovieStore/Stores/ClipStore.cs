using MovieStore.Models.Trailer;
using System.Text.Json;

namespace MovieStore.Stores
{
    public class ClipStore
    {
        public IReadOnlyList<Clip> Clips { get; }

        public ClipStore(IWebHostEnvironment env)
        {
            string path = Path.Combine(env.WebRootPath, "clips", "clips.json");

            if (!File.Exists(path))
            {
                throw new InvalidOperationException($"clips.json is not found: {path}");
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var list = JsonSerializer.Deserialize<List<Clip>>(File.ReadAllText(path), options)
                ?? new List<Clip>();

            Clips = list.OrderBy(c => c.File, StringComparer.Ordinal).ToList();
        }
    }
}
