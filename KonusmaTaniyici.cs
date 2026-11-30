using System.Globalization;
using System.Speech.Recognition;

namespace SpeechApp
{
    // Speech-to-Text: mikrofondan gelen konuşmayı metne çevirir.
    // Windows'ta yüklü konuşma tanıyıcısını (System.Speech) ve serbest dikte dilbilgisini kullanır.
    public class KonusmaTaniyici : IDisposable
    {
        private SpeechRecognitionEngine? motor;

        public event Action<string>? MetinTanindi;     // tanınan cümle
        public event Action<int>? SesSeviyesi;         // 0-100, mikrofonun aldığı ses düzeyi
        public event Action<string>? Hata;

        public bool Dinliyor { get; private set; }

        // Bilgisayarda yüklü tanıyıcıların dilleri (ör. "en-US")
        public static List<string> YukluDiller()
        {
            return SpeechRecognitionEngine.InstalledRecognizers()
                .Select(r => r.Culture.Name)
                .Distinct()
                .ToList();
        }

        // Dinlemeyi başlatır. Mikrofon ya da tanıyıcı yoksa açıklayıcı bir hata fırlatır.
        public void Baslat(string dil)
        {
            if (Dinliyor)
                return;

            RecognizerInfo? bilgi = SpeechRecognitionEngine.InstalledRecognizers()
                .FirstOrDefault(r => r.Culture.Name == dil);
            if (bilgi == null)
                throw new InvalidOperationException(
                    $"\"{dil}\" dili için konuşma tanıyıcısı yüklü değil. " +
                    "Windows Ayarlar > Saat ve dil > Konuşma bölümünden dil paketi eklenebilir.");

            motor?.Dispose();
            motor = new SpeechRecognitionEngine(new CultureInfo(dil));
            motor.LoadGrammar(new DictationGrammar());   // serbest konuşma (dikte)

            motor.SpeechRecognized += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(e.Result.Text))
                    MetinTanindi?.Invoke(e.Result.Text);
            };
            motor.AudioLevelUpdated += (s, e) => SesSeviyesi?.Invoke(e.AudioLevel);
            motor.RecognizeCompleted += (s, e) =>
            {
                if (e.Error != null)
                    Hata?.Invoke($"Tanıma durdu: {e.Error.Message}");
            };

            try
            {
                motor.SetInputToDefaultAudioDevice();
            }
            catch (InvalidOperationException)
            {
                motor.Dispose();
                motor = null;
                throw new InvalidOperationException(
                    "Mikrofon bulunamadı veya kullanılamıyor. Mikrofonun bağlı olduğundan ve " +
                    "Windows gizlilik ayarlarında mikrofon iznin açık olduğundan emin olun.");
            }

            motor.RecognizeAsync(RecognizeMode.Multiple);   // durdurulana kadar sürekli dinle
            Dinliyor = true;
        }

        public void Durdur()
        {
            if (!Dinliyor || motor == null)
                return;

            motor.RecognizeAsyncCancel();
            Dinliyor = false;
            SesSeviyesi?.Invoke(0);
        }

        public void Dispose()
        {
            Durdur();
            motor?.Dispose();
        }
    }
}
