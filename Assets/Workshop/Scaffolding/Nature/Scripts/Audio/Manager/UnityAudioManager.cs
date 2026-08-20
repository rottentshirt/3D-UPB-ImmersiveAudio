using System;
using NaughtyAttributes;
using UnityEngine;
using Workshop.Scaffolding.Nature.Scripts.Collectible;
using Workshop.Scaffolding.Nature.Scripts.Player;
using UnityEngine.Audio;

namespace Workshop.Scaffolding.Nature.Scripts.Audio.Manager
{
    public class UnityAudioManager : AudioManager
    {
        public AudioMixer audioMixer;
        public AudioMixerSnapshot defaultSnapshot;
        public AudioMixerSnapshot underwaterSnapshot;

        public AudioSource footstepSource;

        public AudioClip[] footstepStoneSounds;
        public AudioClip[] footstepDirtSounds;
        public AudioClip[] footstepWoodSounds;

        public AudioSource musicSource;
        public AudioClip musicClip;

        public AudioSource daySource;
        public AudioClip dayAmbientSound;

        public AudioSource nightSource;
        public AudioClip nightAmbientSound;

        // pt taskul bonus
        public AudioClip collectibleSound;

        private void Start()
        {
            
            musicSource.clip = musicClip;
            musicSource.loop = true;
            musicSource.volume = 1f;
            musicSource.Play();
            
            daySource.clip = dayAmbientSound;
            daySource.loop = true;
            daySource.volume = 1f;
            daySource.Play();

            nightSource.clip = nightAmbientSound;
            nightSource.loop = true;
            nightSource.volume = 0f;
            nightSource.Play();

            if (CollectibleTracker.Instance != null)
            {
                CollectibleTracker.Instance.OnCollectibleGathered += HandleCollectibleCollected;
            }
        }

        private void OnEnable()
        {
            fpsController.OnFootstepDetected += HandleFootstepDetected;

            dayNightCycleController.OnDayNightCycleValueChanged += HandleDayNightBlendChanged;

            CollectibleTracker.Instance.OnCollectibleGathered += HandleCollectibleCollected;
            
            audioOptionsUIController.OnAudioOptionChanged += HandleAudioOptionChanged;

            waterVolumeDetector.OnUnderwaterStateChanged += HandleUnderwaterStateChanged;
        }

        private void OnDisable()
        {
            fpsController.OnFootstepDetected -= HandleFootstepDetected;

            dayNightCycleController.OnDayNightCycleValueChanged -= HandleDayNightBlendChanged;

            CollectibleTracker.Instance.OnCollectibleGathered -= HandleCollectibleCollected;

            audioOptionsUIController.OnAudioOptionChanged -= HandleAudioOptionChanged;

            waterVolumeDetector.OnUnderwaterStateChanged -= HandleUnderwaterStateChanged;

        }

        private void HandleUnderwaterStateChanged(bool isUnderwater)
        {
            if(isUnderwater) underwaterSnapshot.TransitionTo(0.1f);
            else defaultSnapshot.TransitionTo(0.1f);
        }

        private void HandleFootstepDetected(AudioUtils.AudioSurfaceType type, float speed)
        {
            switch (type)
            {
                case AudioUtils.AudioSurfaceType.Dirt:
                    PlayRandomFootstep(footstepDirtSounds);
                    break;
                case AudioUtils.AudioSurfaceType.Stone:
                    PlayRandomFootstep(footstepStoneSounds);
                    break;
                case AudioUtils.AudioSurfaceType.Wood:
                    PlayRandomFootstep(footstepWoodSounds);
                    break;
                case AudioUtils.AudioSurfaceType.None:
                    PlayRandomFootstep(footstepDirtSounds);
                    break;
                default:
                    PlayRandomFootstep(footstepDirtSounds);
                    break;
            }
        }

        private void PlayRandomFootstep(AudioClip[] clips)
        {
            if (footstepSource == null || clips == null || clips.Length == 0) return;

            int index = UnityEngine.Random.Range(0, clips.Length);
            footstepSource.PlayOneShot(clips[index]);
        }

        private void HandleDayNightBlendChanged(float blendValue)
        {
            if (daySource == null || nightSource == null) return;
            float t = blendValue;
            daySource.volume = Mathf.Cos(t * Mathf.PI * 0.5f);
            nightSource.volume = Mathf.Sin(t * Mathf.PI * 0.5f);
        }

        private void HandleCollectibleCollected(CollectibleData data)
        {
            if (collectibleSound == null) return;

            GameObject audioSourceObject = new GameObject("CollectibleSound_Temp");
            audioSourceObject.transform.position = data.Position;

            AudioSource source = audioSourceObject.AddComponent<AudioSource>();
            source.clip = collectibleSound;
            source.spatialBlend = 1f; // 3D sound
            source.Play();

            Destroy(audioSourceObject, collectibleSound.length);
        }

        private void HandleAudioOptionChanged(AudioUtils.AudioOptionType type, float value)
        {
            value = Mathf.Clamp(value, 0.001f,1f);
            var dbValue = Mathf.Log10(value) * 20;
            switch (type)
            {
                case AudioUtils.AudioOptionType.Master:
                    audioMixer.SetFloat("MasterVolume",dbValue);
                    break;
                case AudioUtils.AudioOptionType.SFX:
                    audioMixer.SetFloat("SFXVolume",dbValue);
                    break;
                case AudioUtils.AudioOptionType.Ambience:
                    audioMixer.SetFloat("AmbientVolume",dbValue);
                    break;
                case AudioUtils.AudioOptionType.Music:
                    audioMixer.SetFloat("MusicVolume",dbValue);
                    break;
                default:
                    break;
            }
        }
    }
    

    
}
