using System.Collections;
using UnityEngine;

// เล่นเพลงและเสียงประกอบทั้งเกม
// - เพลง: เฟดเข้าตอนเริ่ม เฟดออกตอนใกล้จบ แล้ววนเล่นใหม่ เปลี่ยนเพลงจะเฟดเพลงเก่าออกก่อน
// - เสียงคลิกปุ่ม: หน้าเมนูใช้ uiClickSound ในเกมใช้ clickSound (UIBuilder เรียกให้ทุกปุ่ม)
public class AudioManager : MonoBehaviour
{
    const float MusicFadeIn = 1.5f;
    const float MusicFadeOut = 1.5f;
    const float MusicSwitchFade = 0.8f;

    // ความดังที่ผู้เล่นตั้งไว้ในหน้าตั้งค่า (เก็บในเครื่อง อยู่ข้ามการปิดเกม)
    const string MusicVolumeKey = "TalesOfAlchemist.MusicVolume";
    const string SfxVolumeKey = "TalesOfAlchemist.SfxVolume";

    GameConfig config;
    AudioSource sfxSource;
    AudioSource musicSource;
    AudioSource brewingSource;
    Coroutine musicRoutine;

    // อยู่หน้าเมนูหลักหรือไม่ (ใช้เลือกเสียงคลิก)
    public bool isInMenu;

    // ความดัง 0 ถึง 1 (ค่าเริ่มต้นมาจาก GameConfig)
    public float musicVolume { get; private set; }
    public float sfxVolume { get; private set; }

    public void Setup(GameConfig gameConfig)
    {
        config = gameConfig;
        sfxSource = CreateSource();
        musicSource = CreateSource();
        brewingSource = CreateSource();

        musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, config.musicVolume);
        sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, config.sfxVolume);

        UIBuilder.onButtonClick = PlayButtonClick;
    }

    // ---------- ปรับความดัง (เรียกจากหน้าตั้งค่า) ----------

    public void SetMusicVolume(float volume)
    {
        musicVolume = volume;
        PlayerPrefs.SetFloat(MusicVolumeKey, volume);
    }

    public void SetSfxVolume(float volume)
    {
        sfxVolume = volume;
        brewingSource.volume = volume;
        PlayerPrefs.SetFloat(SfxVolumeKey, volume);
    }

    // บันทึกค่าลงเครื่อง (เรียกตอนปิดหน้าตั้งค่า)
    public void SaveVolume()
    {
        PlayerPrefs.Save();
    }

    AudioSource CreateSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        return source;
    }

    // ---------- เสียงประกอบ ----------

    public void PlaySfx(AudioClip clip)
    {
        PlaySfx(clip, 1f);
    }

    // boost = ขยายเสียงเพิ่มเฉพาะเสียงนี้ (เกิน 1 = ดังกว่าเสียงอื่น)
    void PlaySfx(AudioClip clip, float boost)
    {
        if (clip != null) sfxSource.PlayOneShot(clip, sfxVolume * boost);
    }

    void PlayButtonClick()
    {
        if (isInMenu)
            PlaySfx(config.uiClickSound, config.uiClickBoost);
        else
            PlaySfx(config.clickSound);
    }

    // เสียงปรุงยาเล่นแยก เพื่อหยุดได้ตอนปรุงเสร็จ
    public void PlayBrewing()
    {
        if (config.brewingSound == null) return;
        brewingSource.clip = config.brewingSound;
        brewingSource.volume = sfxVolume;
        brewingSource.Play();
    }

    public void StopBrewing()
    {
        StartCoroutine(FadeVolume(brewingSource, brewingSource.volume, 0f, 0.3f, true));
    }

    // ---------- เพลง ----------

    // เปิดเพลงวน (ถ้ามีเพลงเก่าเล่นอยู่ จะเฟดออกก่อน)
    public void PlayMusic(AudioClip clip)
    {
        if (musicRoutine != null) StopCoroutine(musicRoutine);
        musicRoutine = StartCoroutine(SwitchMusic(clip));
    }

    // ปิดเพลงแบบเฟดออก
    public void StopMusic()
    {
        if (musicRoutine != null) StopCoroutine(musicRoutine);
        musicRoutine = StartCoroutine(FadeVolume(musicSource, musicSource.volume, 0f, MusicSwitchFade, true));
    }

    IEnumerator SwitchMusic(AudioClip clip)
    {
        if (musicSource.isPlaying)
            yield return FadeVolume(musicSource, musicSource.volume, 0f, MusicSwitchFade, true);

        if (clip != null) yield return MusicLoop(clip);
    }

    // เฟดเข้า → เล่นจนใกล้จบ → เฟดออก → เริ่มใหม่
    IEnumerator MusicLoop(AudioClip clip)
    {
        float fadeIn = Mathf.Min(MusicFadeIn, clip.length / 3f);
        float fadeOut = Mathf.Min(MusicFadeOut, clip.length / 3f);

        while (true)
        {
            musicSource.clip = clip;
            musicSource.volume = 0f;
            musicSource.Play();
            yield return FadeVolume(musicSource, 0f, musicVolume, fadeIn, false);

            // ระหว่างเล่น ความดังตามแถบเลื่อนในหน้าตั้งค่าทันที
            while (musicSource.isPlaying && musicSource.time < clip.length - fadeOut)
            {
                musicSource.volume = musicVolume;
                yield return null;
            }

            yield return FadeVolume(musicSource, musicSource.volume, 0f, fadeOut, true);
        }
    }

    IEnumerator FadeVolume(AudioSource source, float from, float to, float duration, bool stopAtEnd)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            source.volume = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        source.volume = to;
        if (stopAtEnd) source.Stop();
    }
}
