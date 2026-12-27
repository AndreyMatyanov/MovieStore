using MovieStore.Models.Trailer;
using System.Text.Json;

namespace MovieStore.Stores
{
    public class ClipStore
    {
        private const int MinClipsCount = 20;
        public IReadOnlyList<Clip> Clips { get; }

        public ClipStore(IWebHostEnvironment env)
        {
            if (env.WebRootPath == null)
            {
                throw new InvalidOperationException("wwwroot is not found");
            }
            string pathWithClips = Path.Combine(env.WebRootPath, "clips");
            string path = Path.Combine(pathWithClips, "clips.json");

            if (!File.Exists(path))
            {
                throw new InvalidOperationException($"clips.json is not found: {path}");
            }

            List<Clip> list;

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                list = JsonSerializer.Deserialize<List<Clip>>(File.ReadAllText(path), options)
                    ?? new List<Clip>();
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"clips.json is invalid: {path}", ex);
            }

            if (list.Count < MinClipsCount)
            {
                throw new InvalidOperationException($"Count of clips is less than min. Count of clips: {list.Count}. Min count of clips: {MinClipsCount}");
            }

            HashSet<string> existingFiles = new HashSet<string>();
            for (int i = 0; i < list.Count; i++)
            {

                if (string.IsNullOrWhiteSpace(list[i].File))
                {
                    throw new InvalidOperationException($"File[{i}] name is null or empty");
                }

                if (list[i].Duration <= 0)
                {
                    throw new InvalidOperationException($"Duration of file {list[i].File} is less or equal to zero: {list[i].Duration}");
                }

                if (!File.Exists(Path.Combine(pathWithClips, list[i].File)))
                {
                    throw new InvalidOperationException($"File {list[i].File} does not exist.");
                }

                bool isAdded = existingFiles.Add(list[i].File);

                if (!isAdded)
                {
                    throw new InvalidOperationException($"{list[i].File} already exist");
                }
            }
            Clips = list.OrderBy(c => c.File, StringComparer.Ordinal).ToList();
        }

        public List<Clip> Get()
        {
            return Clips.ToList();
        }
    }
}
