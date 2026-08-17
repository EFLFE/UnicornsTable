using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Nature : UdonSharpBehaviour
{
    [SerializeField] int birdsCount;
    [SerializeField] Vector2 playSoundTimerRange;
    [Space]
    [SerializeField] Transform spotsContainer;
    [SerializeField] GameObject birdAudioSourcePrefab;
    [SerializeField] AudioClip[] birdAudioClips;

    Vector3[] spots;
    AudioSource[] birdAudioSources;

    [Header("Read only")]
    [SerializeField] float timer;
    [SerializeField] float endTimer;

    public bool IsActive
    {
        get => gameObject.activeSelf;
        set => gameObject.SetActive(value);
    }

    private void Start()
    {
        spots = new Vector3[spotsContainer.childCount];
        for (int i = 0; i < spots.Length; i++)
        {
            var s = spotsContainer.GetChild(i);
            spots[i] = s.position;
        }
        Destroy(spotsContainer.gameObject);

        birdAudioSources = new AudioSource[birdsCount];
        for (int i = 0; i < birdsCount; i++)
        {
            var obj = Instantiate(birdAudioSourcePrefab, transform);
            birdAudioSources[i] = obj.GetComponent<AudioSource>();
        }

        endTimer = playSoundTimerRange.y;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= endTimer)
        {
            for (int i = 0; i < birdAudioSources.Length; i++)
            {
                AudioSource a = birdAudioSources[i];
                if (!a.isPlaying)
                {
                    a.transform.position = spots[Random.Range(0, spots.Length)];
                    a.clip = birdAudioClips[Random.Range(0, birdAudioClips.Length)];
                    a.Play();
                    break;
                }
            }
            endTimer = Random.Range(playSoundTimerRange.x, playSoundTimerRange.y);
            timer = 0;
        }
    }

}
