using System.Collections;
using UnityEngine;

public class AudioController : MonoBehaviour
{
	[SerializeField] private AudioSource sfxSource;
	[SerializeField] private AudioSource ambientSource;

	private AudioClip[] lightOnClips;
	private AudioClip[] cardsClips;
	private AudioClip[] selectClips;
	private AudioClip multipleLightsOnClip;
	private AudioClip lightHumClip;

	private void Awake()
	{
		if (sfxSource == null) sfxSource = GetComponent<AudioSource>();

		lightOnClips = Resources.LoadAll<AudioClip>("Sfx/LightOn");
		cardsClips = Resources.LoadAll<AudioClip>("Sfx/Cards");
		selectClips = Resources.LoadAll<AudioClip>("Sfx/Select");
		multipleLightsOnClip = Resources.Load<AudioClip>("Sfx/MultipleLightsOn");
		lightHumClip = Resources.Load<AudioClip>("Sfx/LightHum");
	}

	public void Play(string path)
	{
		sfxSource.PlayOneShot(Resources.Load<AudioClip>(path));
	}

	public IEnumerator PlayAsync(string path)
	{
		sfxSource.PlayOneShot(Resources.Load<AudioClip>(path));
		yield return new WaitUntil(() => !sfxSource.isPlaying);
	}

	public IEnumerator PlayAsync(AudioClip audioClip)
	{
		sfxSource.PlayOneShot(audioClip);
		yield return new WaitUntil(() => !sfxSource.isPlaying);
	}

	public void PlayCardSelect()
	{
		PlayRandomClip(selectClips);
	}

	public void PlayCardMove()
	{
		PlayRandomClip(cardsClips);
	}

	public void PlayLightOn()
	{
		PlayRandomClip(lightOnClips);
	}

	public void PlayMultipleLightsOn()
	{
		if (sfxSource != null && multipleLightsOnClip != null)
		{
			sfxSource.PlayOneShot(multipleLightsOnClip);
		}
	}

	public void StartLightHum(float volume = 0.1f)
	{
		if (ambientSource == null || lightHumClip == null) return;

		ambientSource.clip = lightHumClip;
		ambientSource.loop = true;
		ambientSource.volume = volume;
		ambientSource.Play();
	}

	public void SetLightHumVolume(float volume)
	{
		if (ambientSource != null)
		{
			ambientSource.volume = volume;
		}
	}

	public void Pause()
	{
		ambientSource.Pause();
		sfxSource.Pause();
	}

	public void Resume()
	{
		ambientSource.UnPause();
		sfxSource.UnPause();
	}

	public void StopAmbientAudio()
	{
		if (ambientSource != null) ambientSource.Stop();
	}

	public void StopAllAudio()
	{
		if (sfxSource != null) sfxSource.Stop();
		if (ambientSource != null) ambientSource.Stop();
	}

	private void PlayRandomClip(AudioClip[] clips)
	{
		if (sfxSource == null || clips == null || clips.Length == 0) return;

		int index = Random.Range(0, clips.Length);
		sfxSource.PlayOneShot(clips[index]);
	}
}