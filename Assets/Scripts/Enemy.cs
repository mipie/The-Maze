using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class Enemy : MonoBehaviour
{
    private NavMeshAgent _agent;

    public float chaseDelay = 10f;
    private GameObject _player;
    private bool _isChasing;
    public AudioSource audioSource;
    public AudioClip footStepSound;
    [FormerlySerializedAs("_animator")] public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.enabled = false;
        StartCoroutine(StartChasing());
    }

    // Update is called once per frame
    private void Update()
    {
        if (!_isChasing || _player == null) return;
    
        _agent.SetDestination(_player.transform.position);
        animator.SetBool("isRunning", _agent.velocity.magnitude > 0.1f);
    
        // GameOver seulement si très proche du joueur
        if (_agent.remainingDistance < 1f && !_agent.pathPending)
        {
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
    
        if (!_player)
            Debug.LogError("Player not found");
        else
            Debug.Log("Player found: " + _player.name);
        
        _agent.enabled = true;
        _isChasing = true;
        audioSource.clip = footStepSound;
        audioSource.Play();
        
    }
}
