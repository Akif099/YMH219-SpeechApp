using System.Speech.Synthesis;

namespace SpeechApp
{
    public enum OkumaDurumu { Hazir, Okuyor, Duraklatildi }

    // Text-to-Speech: metni sesli okur.
    // Windows'un yüklü seslerini (ör. Türkçe "Microsoft Tolga") System.Speech ile kullanır.
    public class SesliOkuyucu : IDisposable
    {
        private readonly SpeechSynthesizer sentezleyici = new SpeechSynthesizer();

        public event Action<OkumaDurumu>? DurumDegisti;

        public OkumaDurumu Durum { get; private set; } = OkumaDurumu.Hazir;

        public SesliOkuyucu()
        {
            sentezleyici.SetOutputToDefaultAudioDevice();
            sentezleyici.SpeakCompleted += (s, e) => DurumuAyarla(OkumaDurumu.Hazir);
        }

        // Bilgisayarda yüklü ve kullanılabilir seslerin adları
        public List<string> Sesler()
        {
            return sentezleyici.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => $"{v.VoiceInfo.Name} ({v.VoiceInfo.Culture?.Name ?? "?"})")
                .ToList();
        }

        public void SesSec(string sesGorunenAdi)
        {
            // "Microsoft Tolga (tr-TR)" -> "Microsoft Tolga"
            int parantez = sesGorunenAdi.LastIndexOf(" (", StringComparison.Ordinal);
            string ad = parantez > 0 ? sesGorunenAdi[..parantez] : sesGorunenAdi;
            sentezleyici.SelectVoice(ad);
        }

        // -10 (en yavaş) ile 10 (en hızlı) arası
        public int Hiz
        {
            get => sentezleyici.Rate;
            set => sentezleyici.Rate = Math.Clamp(value, -10, 10);
        }

        public void Oku(string metin)
        {
            Durdur();   // önceki okuma varsa kes
            DurumuAyarla(OkumaDurumu.Okuyor);
            sentezleyici.SpeakAsync(metin);   // Async: arayüz donmaz, okuma arka planda sürer
        }

        public void DuraklatVeyaDevam()
        {
            if (Durum == OkumaDurumu.Okuyor)
            {
                sentezleyici.Pause();
                DurumuAyarla(OkumaDurumu.Duraklatildi);
            }
            else if (Durum == OkumaDurumu.Duraklatildi)
            {
                sentezleyici.Resume();
                DurumuAyarla(OkumaDurumu.Okuyor);
            }
        }

        public void Durdur()
        {
            if (Durum == OkumaDurumu.Hazir)
                return;

            // Duraklatılmış sentezleyici önce devam ettirilmezse iptal tamamlanmaz
            if (Durum == OkumaDurumu.Duraklatildi)
                sentezleyici.Resume();
            sentezleyici.SpeakAsyncCancelAll();
            DurumuAyarla(OkumaDurumu.Hazir);
        }

        private void DurumuAyarla(OkumaDurumu yeni)
        {
            if (Durum == yeni)
                return;
            Durum = yeni;
            DurumDegisti?.Invoke(yeni);
        }

        public void Dispose()
        {
            sentezleyici.SpeakAsyncCancelAll();
            sentezleyici.Dispose();
        }
    }
}
