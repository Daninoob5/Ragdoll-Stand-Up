using UnityEngine;
using System;
using UnityEngine.InputSystem.LowLevel;

public class Explosion : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[SerializeField] private Camera _mainCamera;
	[SerializeField] private Camera _explosionCamera;
    [SerializeField] private float _explosionArea;
    [SerializeField] private float _camSpeed;
    [SerializeField] private float _resetDistance;
    [SerializeField] private float _explosionForce = 1000;
	[SerializeField] private GameObject _effect;
	private GameObject _playerHips=null;
	private Rigidbody _playerRB;
    #endregion

    #region Unity Callbacks
    private void Update()
    {	
		if (_playerHips != null)
		{
            _explosionCamera.transform.LookAt(_playerHips.transform.position);
			if (Vector3.Distance(_explosionCamera.transform.position, _playerHips.transform.position) > _resetDistance)
			{
				//Movimiento de la cámara
				_explosionCamera.transform.position = Vector3.MoveTowards(_explosionCamera.transform.position, _playerHips.transform.position, _camSpeed * Time.deltaTime);
            }
			else if (_playerRB.velocity.magnitude < 3)
			{
				_mainCamera.enabled = true;
				_explosionCamera.enabled = false;
				Vector3 currentPos = _playerHips.transform.position;
				_playerHips.transform.localPosition = Vector3.zero;
				_playerHips.transform.parent.GetComponent<CharacterController>().enabled = false;
				_playerHips.transform.parent.position = currentPos;
                _playerHips.transform.parent.GetComponent<Animator>().enabled = true;
				if (_playerHips.transform.forward.y > 0)
					_playerHips.transform.parent.GetComponent<Animator>().Play("Stand Up");
				else
                    _playerHips.transform.parent.GetComponent<Animator>().Play("Standing Up");
                _playerHips.transform.parent.GetComponent<CharacterController>().enabled = true;
                _playerHips = null;
			}
        }
    }
    private void OnTriggerEnter(Collider other)
	{
		_mainCamera.enabled = false;
		_explosionCamera.enabled = true;
		_explosionCamera.transform.position = other.transform.position+new Vector3(-3,3,0);
		_effect.SetActive(true);
		Animator playerAnim = other.GetComponentInParent<Animator>();
		_playerHips=playerAnim.transform.GetChild(0).gameObject;
		_playerRB = playerAnim.GetComponentInChildren<Rigidbody>();
		if (playerAnim != null)
			playerAnim.enabled = false;

		ExplosionForce();
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireSphere(transform.position, _explosionArea);
	}
	#endregion

	#region Public Methods
	#endregion

	#region Private Methods
	private void ExplosionForce()
	{
		Collider[] objects = Physics.OverlapSphere(transform.position, _explosionArea);
		for (int i = 0; i < objects.Length; i++)
		{
			Rigidbody objectRB = objects[i].GetComponent<Rigidbody>();
			if (objectRB != null)
			{
				objectRB.AddExplosionForce(_explosionForce, transform.position, _explosionArea);
			}
		}
	}


	#endregion
}
