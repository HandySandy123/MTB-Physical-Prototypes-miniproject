using Unity.Mathematics;
using Unity.Mathematics.Geometry;
using UnityEngine;
using Random = Unity.Mathematics.Random;

public class SoundSelector : MonoBehaviour
{
    [SerializeField] private AudioClip[] sounds;
    private (float, float)[] discRanges;
    AudioSource audioSource;
    private MusicPin musicPin;
    private int soundAmt;
    private Random random;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        soundAmt = sounds.Length;
        random = new Random((uint) sounds.Length);
        discRanges = new (float, float)[soundAmt];
        musicPin = FindAnyObjectByType<MusicPin>();
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        var soundRange = Mathf.PI * 2 / soundAmt;
        discRanges[0].Item1 = 0;
        discRanges[0].Item2 = soundRange;
        Debug.Log("Range is: " + discRanges[0].Item1 + " " + discRanges[0].Item2);
        for (int i = 1; i < discRanges.Length; i++)
        {
            discRanges[i].Item1 = discRanges[i - 1].Item2 ;
            discRanges[i].Item2 = soundRange;
            discRanges[i].Item2 *= i+1;
            Debug.Log("Range is: " + discRanges[i].Item1 + " " + discRanges[i].Item2);
        }
    }

    // Update is called once per frame
    void Update()
    {
        float vol = musicPin.R;
        vol = numToRange(vol, 0f, 5f, 0, 1);
        audioSource.volume = vol;
        
        for (int i = 0; i < soundAmt; i++)
        {
            if (musicPin.Theta >= discRanges[i].Item1 && musicPin.Theta < discRanges[i].Item2)
            {
                audioSource.clip = sounds[i];
                if (!audioSource.isPlaying)
                {
                    audioSource.Play();
                }
            }
        }
    }

    private float numToRange(float num, float inMin, float inMax, int outMin, int outMax)
    {
        return outMin + ((num - inMin) / (inMax - inMin) * (outMax - outMin));
    }
}
