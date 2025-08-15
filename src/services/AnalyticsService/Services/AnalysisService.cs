using System.Text.RegularExpressions;
using AnalyticsService.Models;
using AnalyticsService.Interfaces;

namespace AnalyticsService.Services
{
    public class AnalysisService : IAnalyzer
    {
        // Regex compilado para mejor rendimiento
        private static readonly Regex Tokenizer = new(@"\b\w+\b", RegexOptions.Compiled);

        private static readonly HashSet<string> Stopwords = new(new[] {
            "el","la","los","las","un","una","unos","unas","y","o","de","en","por","para","con","al","del","que",
            "es","se","no","a","me","mi","mis","su","sus","te","tu","tus","lo","le","les","nos","os","soy","eres",
            "somos","son","era","fue","muy","mas","más","ya","si","sí","pero","como","esto","esta","estas","estos",
            "ese","esa","eso","esas","esos","the","to","and"
        });

        public object Analyze(IEnumerable<Post> posts) => Analyze(posts.ToList(), 10);
        public object Analyze(List<Post> posts) => Analyze(posts, 10);

        // Sobrecarga con parámetro topN para seleccionar cuántas palabras devolver
        public object Analyze(List<Post> posts, int topN)
        {
            if (posts == null || posts.Count == 0)
            {
                return new {
                    wordLabels = Array.Empty<string>(),
                    wordData = Array.Empty<int>(),
                    postFrequencyLabels = Array.Empty<string>(),
                    postFrequencyData = Array.Empty<int>(),
                    suggestions = Array.Empty<string>(),
                    avgHour = (int?)null
                };
            }

            // --- Palabras más usadas ---
            var allCaptions = string.Join(" ", posts.Select(p => (p.Caption ?? "").ToLowerInvariant()));
            var words = Tokenizer.Matches(allCaptions).Select(m => m.Value);
            var freq = new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
            foreach (var w in words)
            {
                if (w.Length <= 2 || Stopwords.Contains(w)) continue;
                if (!freq.TryAdd(w, 1)) freq[w]++;
            }
            var top = freq.OrderByDescending(kv => kv.Value).Take(Math.Max(1, topN)).ToList();
            var wordLabels = top.Select(kv => kv.Key).ToArray();
            var wordData = top.Select(kv => kv.Value).ToArray();

            // --- Días entre publicaciones ---
            var ordered = posts.OrderBy(p => p.Date).ToList();
            var daysBetween = new List<int>(Math.Max(0, ordered.Count - 1));
            for (int i = 1; i < ordered.Count; i++)
            {
                var diff = (int)Math.Ceiling(Math.Abs((ordered[i].Date - ordered[i-1].Date).TotalDays));
                daysBetween.Add(diff);
            }
            var freqDaysMap = daysBetween.GroupBy(d => d).OrderBy(g => g.Key).ToDictionary(g => g.Key, g => g.Count());
            var postFrequencyLabels = freqDaysMap.Keys.Select(d => $"{d} día{(d==1?"":"s")}").ToArray();
            var postFrequencyData = freqDaysMap.Values.ToArray();

            // --- Hora promedio y sugerencias ---
            int avgHour = (int)Math.Round(posts.Select(p => p.Date.Hour).DefaultIfEmpty(0).Average());

            string[] calorKeywords = { "calor","desierto","ardiente","soleado","bochornoso" };
            string[] desertLocations = { "desierto","canyon","cañón","sahara","atacama","mojave" };

            bool hasHeatRelated = posts.Any(p => {
                var c = (p.Caption ?? "").ToLowerInvariant();
                var l = (p.Location ?? "").ToLowerInvariant();
                return calorKeywords.Any(k => c.Contains(k) || l.Contains(k));
            });
            bool hasDesertPhotos = posts.Any(p => (p.Location ?? "").ToLowerInvariant().Split(' ').Any(l => desertLocations.Any(k => l.Contains(k))));
            bool hasManhattan = posts.Any(p => (p.Location ?? "").ToLowerInvariant().Contains("manhattan"));

            var suggestions = new List<string>
            {
                $"📊 Hora promedio de tus publicaciones: <b>{avgHour:00}:00</b> — intenta publicar alrededor de esa hora."
            };
            if (hasHeatRelated || hasDesertPhotos)
            {
                suggestions.Add(@"🌡️ Tus posts suelen reflejar climas calurosos o desérticos. Considera destinos más frescos o publicar en amaneceres/atardeceres.<br>
<ul>
<li>❄️ <b>Bali, Indonesia</b>: clima tropical agradable.</li>
<li>🏞️ <b>Patagonia</b> (Argentina/Chile): paisajes fríos y montañosos.</li>
<li>🌊 <b>Islandia</b>: ideal para escapar del calor.</li>
</ul>");
            }
            if (hasManhattan)
            {
                suggestions.Add(@"🏙️ ¡Fotos de <b>Manhattan</b>! Para mejorar alcance:<br>
<ul>
<li>📸 Captura la ciudad en diferentes estaciones.</li>
<li>🌃 Muestra eventos o vida nocturna.</li>
<li>🚶‍♀️ Explora barrios menos conocidos.</li>
</ul>");
            }
            if (!hasHeatRelated && !hasDesertPhotos && !hasManhattan)
            {
                suggestions.Add("💡 Sigue publicando y usando captions/ubicaciones detalladas para obtener recomendaciones más personalizadas.");
            }

            return new {
                wordLabels,
                wordData,
                postFrequencyLabels,
                postFrequencyData,
                suggestions,
                avgHour
            };
        }
    }
}
