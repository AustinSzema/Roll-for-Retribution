using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = UnityEngine.Random;

// TODO: Does this script need to be broken up? It has so many references
public class Magnet : MonoBehaviour
{
    [Header("Magnet Positions")]
    //[SerializeField] private Transform _footPosition;

    [SerializeField] private Transform _handPosition;

    [FormerlySerializedAs("_attractImage")] [Header("UI Images")] [SerializeField] private Image handImage;

    [SerializeField] private Sprite _shotgunAttractSprite;
    [SerializeField] private Sprite _shotgunRepelSprite;
    [SerializeField] private Sprite _shotgunDefaultSprite;

    [Header("Root Objects")] [SerializeField]
    private GameObject _attractParticlesRoot;

    
    [SerializeField] private AudioManager _audioManager;

    [SerializeField] private GameObject _repelParticlesRoot;
    [SerializeField] private GameObject _gravityParticlesRoot;
    
    [SerializeField] private ParticleSystem _repelParticles;
    [SerializeField] private ParticleSystem _gravityParticles;

    [SerializeField] public float _slamCooldown = 3.0f;
    [SerializeField] public float _shotgunCooldown = 3.0f;


    [SerializeField] private Animator handAnimator;


    [Header("Player")]
    [SerializeField] private Rigidbody _playerRigidbody;
    [SerializeField] private PlayerController _playerController;

    private GameManager _gameManager;

    
    private void Start()
    {
        _gameManager = GameManager.Instance;

        // caches the reference to the audio manager at start
        _audioManager = AudioManager.Instance;

        _gameManager.flightDuration = _playerController.playerStats._maxFlightDuration;
    }

    private bool _activateMagnet = false;

    private bool _outOfBreathClipPlayed = false;

    private bool _usingShotgun = true;

    private bool canAttractWeapon = true;
    

    private void Update()
    {
        if (!_gameManager.gameIsPaused)
        {

            if (_gameManager.flightDuration <= 0f)
            {
                _gameManager.outOfFuel = true;
            }


            // When the player is holding right mouse button and holding space and has demons in hand and has fuel
            if (Input.GetKey(KeyCode.Space) &&
                _gameManager.flightDuration >= 0)
            {
                // if player is not out of fuel make them fly
                if (!_gameManager.outOfFuel)
                {
                    _outOfBreathClipPlayed = false;
                    _playerRigidbody.AddForce(Vector3.up * 10f);
                    //transform.position = _footPosition.position;
                    _gameManager.playerIsFlying = true;
                    

                    _audioManager.StartFlyingSound();
                    _gameManager.flightDuration -= _playerController.playerStats._fuelDecrementAmount;
                    
                    _playerRigidbody.linearVelocity = new Vector3(_playerRigidbody.linearVelocity.x, _playerController.playerStats._flightForce,
                        _playerRigidbody.linearVelocity.z);
                }
                else if (!_outOfBreathClipPlayed)
                {
                    //_audioManager.PlayInvariableSFX(_outOfBreathClip);
                    _outOfBreathClipPlayed = true;
                }
            }
            else
            {
                if (_gameManager.playerIsFlying == true)
                {
                    _audioManager.StopFlyingSound();
                }

                _gameManager.playerIsFlying = false;
                transform.position = _handPosition.position;
                // _attractParticlesRenderer.material = _attractCenterMaterial;
                // _centerSphere.material = _attractCenterMaterial;
                // _outerSphere.material = _attractOuterMaterial;
                _playerRigidbody.linearVelocity = new Vector3(_playerRigidbody.linearVelocity.x, _playerRigidbody.linearVelocity.y,
                    _playerRigidbody.linearVelocity.z);
            }

            // This makes it so that the player can't just hold the flight ability buttons and have the fuel go from 1 to 0 to 1 over and over again, giving them infinite flight.
            // Makes it so the fuel must regenerate a bit before the player can use flight again 

            if (_gameManager.flightDuration >= _playerController.playerStats._fuelPenaltyThreshold)
            {
                _gameManager.outOfFuel = false;
            }

            // if the player is out of fuel stop flying
            if (_gameManager.flightDuration <= 0)
            {
                _gameManager.outOfFuel = true;
                transform.position = _handPosition.position;
                _gameManager.playerIsFlying = false;
                _audioManager.StopFlyingSound();
            }

            // if the player's fuel is not full and the player is not flying, fill up their fuel
            if (_gameManager.flightDuration < _playerController.playerStats._maxFlightDuration && !_gameManager.playerIsFlying)
            {
                _gameManager.flightDuration += _playerController.playerStats._fuelRechargeAmount;
            }

            // TODO: Consider renaming _flightDuration to _flightFuel
            if (Input.GetMouseButton(0) && canAttractWeapon)
            {
                handAnimator.SetBool(Animator.StringToHash("IsPulling"), true);
                _activateMagnet = true;
                _audioManager.StartPullingSound();
                transform.position = _handPosition.position;
                handImage.sprite = _shotgunAttractSprite;
                _attractParticlesRoot.SetActive(true);
 
            }

            if (Input.GetMouseButtonUp(0))
            {
                handAnimator.SetBool(Animator.StringToHash("IsPulling"), false);
                _activateMagnet = false;
                _audioManager.StopPullingSound();
                _audioManager.PlayPullingEndSound();
                handImage.sprite = _shotgunRepelSprite;
                _attractParticlesRoot.SetActive(false);
                StartCoroutine(ResetHandVisual());
                StartCoroutine(Shoot());
            }


            // //shotgun push
            // if (Input.GetMouseButton(1) && Input.GetMouseButtonDown(0))
            // {
            //     StartCoroutine(ShotgunAbility());
            // }

            //slam 
            if (Input.GetMouseButtonDown(1))
            {
                StartCoroutine(Slam());
            }

            SetWeaponsVelocityAndPosition();
        }
    }

    private IEnumerator ResetHandVisual()
    {
        canAttractWeapon = false;
        yield return new WaitForSeconds(0.2f);
        handImage.sprite = _shotgunDefaultSprite;
        canAttractWeapon = true;

    }

    private bool _slamOnCooldown;

    private IEnumerator Slam()
    {
        if (!_slamOnCooldown)
        {
            handAnimator.SetTrigger(Animator.StringToHash("Slam"));
            _slamOnCooldown = true;
            _audioManager.PlaySlamSound();

            handImage.sprite = _shotgunRepelSprite;
            _attractParticlesRoot.SetActive(false);
            _gravityParticlesRoot.SetActive(true);
            _gravityParticles.Clear();
            _gravityParticles.Play();
            
            foreach (Weapon magnetic in WeaponManager.weapons)
            {
                if (magnetic.IsVisible())
                {
                    magnetic.Snap();    
                }
                
            }
            
            yield return new WaitForSeconds(_slamCooldown);
            _slamOnCooldown = false;
        }
    }

    private bool _shotgunOnCooldown;

    //private GameManager.ActiveShotType _currentShotType;

    
    /// <summary>
    ///  Make it so that the longer you charge the farther you shoot and match with the audio. Cap out after the audio ends with the current shoot force as the max.
    /// </summary>
    /// <returns></returns>
    private IEnumerator Shoot()
    {
        if (!_shotgunOnCooldown)
        {
            _shotgunOnCooldown = true;

            _audioManager.PlayShotgunSound();
            
            

            // switch (_currentShotType)
            // {
            //     case GameManager.ActiveShotType.Shotgun:
            //         _audioManager.PlayShotgunSound();
            //         break;
            //     case GameManager.ActiveShotType.Rocket:
            //         _audioManager.PlaySniperSound();
            //         break;
            //     case GameManager.ActiveShotType.Spray:
            //         _audioManager.PlaySpraySound();
            //         break;
            //     case GameManager.ActiveShotType.Beam:
            //         break;
            //     default:
            //         break;
            // }

            handImage.sprite = _shotgunRepelSprite;

            _attractParticlesRoot.SetActive(false);
            _repelParticlesRoot.SetActive(true);
            _repelParticles.Clear();
            _repelParticles.Play();
                        
            foreach (Weapon magnetic in WeaponManager.weapons)
            {
                if (magnetic.IsVisible())
                {
                    Rigidbody rb = magnetic.Rb;
                    if (rb != null)
                    {
                        rb.isKinematic = false;
                    }
                }
            }

            int index = 0;
            
            foreach (Weapon magnetic in WeaponManager.weapons)
            {
                if (magnetic.IsVisible())
                {
                    if (magnetic is PatternShot pattern)
                    {
                        pattern.Shoot(transform.forward, index);
                        index++;
                    }
                    else
                    {
                        magnetic.Shoot(transform.forward);
                    }
                    
                }
            }
            
                
            _activateMagnet = false;

            yield return new WaitForSeconds(_shotgunCooldown);
            _shotgunOnCooldown = false;
        }
    }

    private void FixedUpdate()
    {
        SetWeaponsVelocityAndPosition();
    }

    private void SetWeaponsVelocityAndPosition()
    {
        _gameManager.pullingInDemons = _activateMagnet;

        if (_activateMagnet)
        {
            foreach (Weapon magnetic in WeaponManager.weapons)
            {
                if (magnetic.gameObject.activeInHierarchy && magnetic.IsVisible())
                {
                    Rigidbody rb = magnetic.Rb;

                    if (rb != null)
                    {
                        // Distance threshold to decide when to snap
                        float snapDistance = 3f; // Adjust as needed
                        float distance = Vector3.Distance(magnetic.transform.position, transform.position);

                        if (distance <= snapDistance)
                        {
                            // Snap directly to the hand position if within snapping range
                            rb.isKinematic = true;
                            magnetic.transform.position = transform.position;
                        }
                        else
                        {
                            // Otherwise, attract toward the hand position
                            rb.isKinematic = false;
                            magnetic.Attract(transform.position); // Use the Attract method for gradual movement
                        }
                    }
                }
            }
        }
        else
        {
            // Reset the objects to non-kinematic when not magnetized
            foreach (Weapon weapon in WeaponManager.weapons)
            {
                if (weapon.gameObject.activeInHierarchy)
                {
                    Rigidbody rb = weapon.Rb;
                    if (rb != null)
                    {
                        rb.isKinematic = false;
                    }
                }
            }
        }
    }


}