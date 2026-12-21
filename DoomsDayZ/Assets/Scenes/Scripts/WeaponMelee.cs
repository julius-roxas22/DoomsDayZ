using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameCharacterControllerSystem;
using IndieGameAudioSystem;
using IndieGameManagersSystem;
using IndieGamePoolingSystem;

namespace IndieGameInventorySystem
{
    public class WeaponMelee : WeaponBase
    {
        [Header("Weapon Data")]
        public WeaponMeleeData _WeaponMeleeData;

        [Space(17)]
        [Header("Basic Details Setup")]
        [SerializeField] private float reachedEndDistanceForce;

        [HideInInspector] public Vector3 _StartPointPosition; // this variable is starting point of position when the weapon is throw --
        [HideInInspector] public BoxCollider _BoxCollider;

        private AudioProgress progress;
        private AudioSource throwAudioSource;
        private AudioSource collidedAudioSource;
        //       private WeaponMeleeData weaponMeleedata;
        private int throwDamage;

        //hold if particle vfx does exist and to timing for disable
        private Character damageTaker;
        private ParticleSystem particleVfx;

        public override void Awake()
        {
            _BoxCollider = GetComponent<BoxCollider>();
            progress = GetComponent<AudioProgress>();
        }

        public override void Update()
        {
            if (_IsThrowing)
            {
                // just to check the distance between the melee weapon and max travel distance
                // just keep moving and rotating the melee weapon 
                if ((_StartPointPosition - transform.position).sqrMagnitude <= maxDistance)
                {
                    transform.position += _MoveDirection * travelSpeed * Time.deltaTime;
                    transform.Rotate(rotateDirection * Time.deltaTime);
                }
                else
                {
                    //stop moving and rotating when melee weapon is reached the max travel distance
                    _RigidBody.isKinematic = false;
                    _BoxCollider.isTrigger = false;
                    _IsThrowing = false;
                    _RigidBody.AddForce(_MoveDirection * reachedEndDistanceForce);
                }

                throwAudioSource = AudioManager._GetInstance._GetAudioSource(progress, _EAudioType.THROW);
                throwAudioSource.clip = progress._GetClip(_EAudioType.THROW);
                throwAudioSource.pitch = 2.5f; // how fast the sound effect
                throwAudioSource.loop = true;
                if (!throwAudioSource.isPlaying)
                {
                    throwAudioSource.Play();
                }
            }
            else
            {
                if (null != throwAudioSource && throwAudioSource.isPlaying)
                {
                    throwAudioSource.Stop();
                }

                if (null != particleVfx && null != damageTaker)
                {
                    particleVfx.gameObject.GetComponent<ParticleAndVFXPoolObject>()._ScheduleTurnOff(damageTaker, 2.1f);
                    particleVfx = null;
                    damageTaker = null;
                }
            }

            //show up the the detailed
            if (null != _Light)
            {
                _Light.enabled = transform.parent == null;
                _WeaponContainer.gameObject.SetActive(transform.parent == null);
            }
        }

        public override void OnTriggerEnter(Collider col)
        {
            if (!_IsThrowing) // take only damage when its throwing
            {
                return;
            }

            foreach (string ignore in ignoreCollisions)//ignore entry of object in the list when its collided
            {
                if (col.gameObject.CompareTag(ignore))
                {
                    _BoxCollider.isTrigger = false;
                    _RigidBody.isKinematic = false;
                    _IsThrowing = false;
                }
            }

            Character ownerTriggered = col.transform.root.GetComponent<Character>();

            if (null == ownerTriggered)
            {
                return;
            }

            if (ownerTriggered.gameObject == _Attacker.gameObject)
            {
                return;
            }

            Collider collidedPart = ownerTriggered._CharacterRagdoll._GetCollidedPart(col);

            if (null == collidedPart)
            {
                return;
            }

            if (isCollided)
            {
                return;
            }

            if (_EnabledStucked)
            {
                _BoxCollider.isTrigger = true;
                transform.parent = collidedPart.transform;
                transform.localPosition = collidedPart.transform.localPosition + piercePosition;
                transform.localRotation = Quaternion.LookRotation(_Attacker.transform.right);
            }
            else
            {
                _BoxCollider.isTrigger = false;
                _RigidBody.isKinematic = false;
            }

            bloodHitEffect(ownerTriggered, col);
            ownerTriggered._HealthSystem._WeaponProjectileStuck = gameObject;// just to add into weapon stuck projectile; just to add a fail safe when dead body vanished
            isCollided = true;
            _IsThrowing = false;
            throwDamage = Random.Range(_WeaponMeleeData._Damage, _WeaponMeleeData._Damage + 20);
            TriggerDetector triggerPart = col.GetComponent<TriggerDetector>();
            if (null != triggerPart)
            {
                ownerTriggered._DamageDetector._TakeDamage(
                    new Vector3(_XForce, _YForce, _ZForce),
                    _Attacker,
                    triggerPart,
                    throwDamage);
            }

            //put the audio source here
            collidedAudioSource = AudioManager._GetInstance._GetAudioSource(progress, _EAudioType.COLLIDE);
            collidedAudioSource.clip = progress._GetClip(_EAudioType.COLLIDE);
            if (!collidedAudioSource.isPlaying)
            {
                collidedAudioSource.Play();
            }
        }

        private void bloodHitEffect(Character damageTaker, Collider damagePart)
        {
            GameObject obj = PoolObjectManager._GetInstance._GetParticleAndVFXPoolLoader._GetPool(damageTaker, _EParticleAndVFXPoolType.Blood_Hit_Effect, 1);
            if (null != obj)
            {
                obj.transform.parent = damagePart.transform;
                obj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                particleVfx = obj.GetComponent<ParticleSystem>();
                this.damageTaker = damageTaker;
            }
        }

        public void _ResetWeaponData()
        {
            _Attacker = null;
            isCollided = false;
        }
    }
}

