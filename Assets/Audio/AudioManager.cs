using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    static bool hasTrackAvailable = true;
    static EventInstance currentMusicTrack;
    static EventReference delayMusicTrack;

    public static void PlayOneShot(EventReference audio, Vector3 position = default) => RuntimeManager.PlayOneShot(audio, position);

    public static void PlayTrack(EventReference audio)
    {
        if (currentMusicTrack.isValid())
        {
            currentMusicTrack.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            currentMusicTrack.release();
        }
        if (!RuntimeManager.HaveAllBanksLoaded || RuntimeManager.AnySampleDataLoading())
        {
            hasTrackAvailable = false;
            delayMusicTrack = audio;
        } 
        else {
            hasTrackAvailable = true;
            currentMusicTrack = RuntimeManager.CreateInstance(audio);
            currentMusicTrack.start();
        }
    }

    /// <summary>
    /// Starts a looping sound and returns its instance. Stop it later with StopLoop.
    /// </summary>
    public static EventInstance StartLoop(EventReference audio, Vector3 position = default)
    {
        var instance = RuntimeManager.CreateInstance(audio);
        instance.set3DAttributes(RuntimeUtils.To3DAttributes(position));
        instance.start();
        return instance;
    }

    /// <summary>
    /// Stops and releases a looping sound started with StartLoop. Safe to call on an invalid or stopped instance.
    /// </summary>
    public static void StopLoop(ref EventInstance instance)
    {
        if (!instance.isValid()) return;
        instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        instance.release();
        instance.clearHandle();
    }

    void Update()
    {
        if(RuntimeManager.HaveAllBanksLoaded && !hasTrackAvailable && !RuntimeManager.AnySampleDataLoading())
        {
            DelayPlayTrack(delayMusicTrack);
        }
    }

    static void DelayPlayTrack(EventReference audio)
    {
        hasTrackAvailable = true;
        currentMusicTrack = RuntimeManager.CreateInstance(audio);
        currentMusicTrack.start();
    }

    public static bool IsPlaying(EventReference audio)
    {
        if (audio.IsNull)
            return false;

        RuntimeManager.StudioSystem.getEventByID(audio.Guid, out EventDescription description);
        if (!description.isValid())
            return false;

        description.getInstanceList(out EventInstance[] instances);
        foreach (EventInstance instance in instances)
        {
            instance.getPlaybackState(out PLAYBACK_STATE state);
            if (state != PLAYBACK_STATE.STOPPED)
                return true;
        }

        return false;
    }
}