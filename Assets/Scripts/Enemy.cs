using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class Enemy : MonoBehaviour
{
    private NavMeshAgent _agent;
    private Renderer[] _renderers;

    private GameObject _player;
    
    [Header("Enemy Settings")]
    public float chaseDelay = 10f;
    
    private bool _isChasing;
    
    [Header("Audio")]
    public AudioSource roarSource;
    [FormerlySerializedAs("StepSource")] public AudioSource stepSource;
    public AudioClip footStepSound;
    public AudioClip roarSound;
    
    [Header("Animations")]
    private Animator _animator;
    

    private void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.enabled = false;
        _renderers = GetComponentsInChildren<Renderer>();
        _animator = GetComponentInChildren<Animator>();
        
        foreach (var r in _renderers) r.enabled = false;
        StartCoroutine(StartChasing());
    }

    // Update is called once per frame
    private void Update()
    {
        if (!_isChasing || _player == null) return;
    
        _agent.SetDestination(_player.transform.position);
        _animator.SetBool("isRunning", _agent.velocity.magnitude > 0.1f);

        if (_agent.remainingDistance < 0.09f)
        {
            _animator.SetBool("Attacking", true);
        }
        
        // GameOver seulement si très proche du joueur
        if (_agent.remainingDistance < 0.5f && !_agent.pathPending)
        {
            roarSource.PlayOneShot(roarSound, 1f);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            PlayerPrefs.SetFloat("TimeRemaining", UIManager.Instance.timer);
            SceneManager.LoadScene("GameOver");
        }
    }

    private IEnumerator StartChasing()
    {
        yield return new WaitForSeconds(chaseDelay);
        _player = GameObject.FindWithTag("Player");
        foreach (var r in _renderers)  r.enabled = true;
        
    
        if (!_player)
            Debug.LogError("Player not found");
        else
            Debug.Log("Player found: " + _player.name);
        _agent.enabled = true;
        _isChasing = true;
        roarSource.spatialBlend = 0f;
        roarSource.PlayOneShot(roarSound, 1f);
        yield return new WaitForSeconds(roarSound.length);
        stepSource.clip = footStepSound;
        stepSource.Play();
    }
}
