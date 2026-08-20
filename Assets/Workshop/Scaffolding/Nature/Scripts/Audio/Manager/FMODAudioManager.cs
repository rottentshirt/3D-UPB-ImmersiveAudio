#if FMOD_INSTALLED

using System.Data.Common;
using System.Runtime.InteropServices.WindowsRuntime;
using FMOD.Studio;
using FMODUnity;
using NaughtyAttributes;
using UnityEngine;
using Workshop.Scaffolding.Nature.Scripts.Collectible;

namespace Workshop.Scaffolding.Nature.Scripts.Audio.Manager
{
    public class FMODAudioManager : AudioManager
    {
        [SerializeField, BoxGroup("FMOD Events")]
        private EventReference footstepEvent;

        [SerializeField, BoxGroup("FMOD Events")]
        private EventReference jumpEvent;

        [SerializeField, BoxGroup("FMOD Events")]
        private EventReference ambientEvent;

        [SerializeField, BoxGroup("FMOD Events")]
        private EventReference collectiblePickupEvent;

        [SerializeField, BoxGroup("FMOD Events")]
        private EventReference collectibleRemovedEvent;

        [SerializeField, BoxGroup("FMOD Events")]
        private EventReference musicEvent;

        [SerializeField, BoxGroup("FMOD Events")]
        private EventReference underwaterSnapshot;

        [SerializeField, BoxGroup("FMOD VCAs")]
        private string vcaMaster = "vca:/VCA_Master";

        [SerializeField, BoxGroup("FMOD VCAs")]
        private string vcaSFX = "vca:/VCA_SFX";

        [SerializeField, BoxGroup("FMOD VCAs")]
        private string vcaAmbience = "vca:/VCA_Ambience";

        [SerializeField, BoxGroup("FMOD VCAs")]
        private string vcaMusic = "vca:/VCA_Music";

        private EventInstance ambientEventInstance;
        private EventInstance musicEventInstance;
        private EventInstance underwaterSnapshotInstance;

        private CollectibleTracker cachedTracker;



        private void Start()
        {
            ambientEventInstance = RuntimeManager.CreateInstance(ambientEvent);
            ambientEventInstance.start();
            musicEventInstance = RuntimeManager.CreateInstance(musicEvent);
            musicEventInstance.start();
            musicEventInstance.setParameterByName("MusicState", 0);

            underwaterSnapshotInstance = RuntimeManager.CreateInstance(underwaterSnapshot);
        }

        private void OnDestroy()
        {
            ambientEventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            ambientEventInstance.release();
            musicEventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            musicEventInstance.release();
            underwaterSnapshotInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            underwaterSnapshotInstance.release();
            
        }

        private void OnEnable()
        {
            fpsController.OnFootstepDetected += HandleFootstepDetected;
            fpsController.OnJump += HandleJump;
            dayNightCycleController.OnDayNightCycleValueChanged += HandleDayNightCycleValueChanged;
            cachedTracker = CollectibleTracker.Instance;
            audioOptionsUIController.OnAudioOptionChanged += HandleAudioOptions;
            if (cachedTracker != null)
                cachedTracker.OnCollectibleGathered += HandleCollectibleGathered;
            cachedTracker.OnCollectibleRemoved += HandleCollectibleRemoved;

            waterVolumeDetector.OnUnderwaterStateChanged += HandleUnderwaterStateChanged;
        }

        private void OnDisable()
        {
            fpsController.OnFootstepDetected -= HandleFootstepDetected;
            fpsController.OnJump -= HandleJump;
            dayNightCycleController.OnDayNightCycleValueChanged -= HandleDayNightCycleValueChanged;
            audioOptionsUIController.OnAudioOptionChanged -= HandleAudioOptions;
            if (cachedTracker != null)
                cachedTracker.OnCollectibleGathered -= HandleCollectibleGathered;
            cachedTracker.OnCollectibleRemoved -= HandleCollectibleRemoved;
            waterVolumeDetector.OnUnderwaterStateChanged -= HandleUnderwaterStateChanged;
        }

        private void HandleUnderwaterStateChanged(bool isUnderwater)
        {
            if(isUnderwater) underwaterSnapshotInstance.start();
            else underwaterSnapshotInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }

        private void HandleCollectibleGathered(CollectibleData data)
        {
            Debug.Log("Collectible gathered, clip=" + data.Clip);
            var inst = RuntimeManager.CreateInstance(collectiblePickupEvent);
            var fmodPosition = data.Position.To3DAttributes();
            inst.set3DAttributes(fmodPosition);

            ProgrammerInstrumentService.SetupAndStartWithAudioClip(inst, data.Clip);

            UpdateMusicState(data.Count);

        }

        private void HandleCollectibleRemoved(int count)
        {
            RuntimeManager.PlayOneShot(collectibleRemovedEvent);
            UpdateMusicState(count);
        }

        private void UpdateMusicState(int count)
        {
            if (count == 0)
                musicEventInstance.setParameterByName("MusicState", 0);
            else if (count >= 1 && count <= 2)
                musicEventInstance.setParameterByName("MusicState", 1);
            else if (count >= 3 && count <= 4)
                musicEventInstance.setParameterByName("MusicState", 2);
            else if (count >= 5)
                musicEventInstance.setParameterByName("MusicState", 3);
        }
        private void HandleAudioOptions(AudioUtils.AudioOptionType type, float volume)
        {
            string vcaPath = type switch
            {
                AudioUtils.AudioOptionType.Master => vcaMaster,
                AudioUtils.AudioOptionType.SFX => vcaSFX,
                AudioUtils.AudioOptionType.Ambience => vcaAmbience,
                AudioUtils.AudioOptionType.Music => vcaMusic,
                _ => vcaMaster,
            };

            var vca = RuntimeManager.GetVCA(vcaPath);
            vca.setVolume(volume);
        }

        private void HandleJump()
        {
            RuntimeManager.PlayOneShot(jumpEvent);
        }
        private void HandleFootstepDetected(AudioUtils.AudioSurfaceType type, float speed)
        {
            var inst = RuntimeManager.CreateInstance(footstepEvent);

            inst.setParameterByNameWithLabel("MaterialType", type.ToString());
            inst.start();
        }

        private void HandleDayNightCycleValueChanged(float value)
        {
            ambientEventInstance.setParameterByName("AmbientBlend", value);
        }
    }
}

#endif