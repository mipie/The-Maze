using System.Collections.Generic;
using UnityEngine;

public class RoarScript : MonoBehaviour
{
    [Header("Roar config")]
    public AudioClip roarSound;
    public AudioSource roarSoundSource;
    
    private GameObject _player;

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        Roar();
    }

    private void Roar()
    {
        if (!_player) return;
        float distance = Vector3.Distance(_player.transform.position, transform.position);
        if (distance <= 5f && !roarSoundSource.isPlaying)
        {
            roarSoundSource.clip = roarSound;
            roarSoundSource.Play();
        }
        
    }
}
