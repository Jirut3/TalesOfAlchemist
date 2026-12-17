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

    GameConfig config;
    AudioSource sfxSource;
    AudioSource musicSource;
    AudioSource brewingSource;
    Coroutine musicRoutine;

    // อยู่หน้าเมนูหลักหรือไม่ (ใช้เลือกเสียงคลิก)
    public bool isInMenu;

    public void Setup(GameConfig gameConfig)
    {
        config = gameConfig;
        sfxSource = CreateSource();
        musicSource = CreateSource();
        brewingSource = CreateSource();

        UIBuilder.onButtonClick = PlayButtonClick;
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
        if (clip != null) sfxSource.PlayOneShot(clip, config.sfxVolume);
    }

    void PlayButtonClick()
    {
        PlaySfx(isInMenu ? config.uiClickSound : config.clickSound);
    }

    // เสียงปรุงยาเล่นแยก เพื่อหยุดได้ตอนปรุงเสร็จ
    public void PlayBrewing()
    {
        if (config.brewingSound == null) return;
        brewingSource.clip = config.brewingSound;
        brewingSource.volume = config.sfxVolume;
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
            yield return FadeVolume(musicSource, 0f, config.musicVolume, fadeIn, false);

            while (musicSource.isPlaying && musicSource.time < clip.length - fadeOut)
                yield return null;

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
