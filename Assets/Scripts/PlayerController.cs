using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueAmount = 15f;
    [SerializeField] float baseSpeed = 15f;
    [SerializeField] float boostSpeed = 20f;
    InputAction moveAction;
    Rigidbody2D myRigidBody;
    Vector2 moveVector;
    SurfaceEffector2D surfaceEffector2D;
    bool canControlPlayer = true;
    float previousRotation;
    float totalRotation;
    [SerializeField] ScoreManager scoreManager;

    [SerializeField] ParticleSystem powerupParticles;
    int activePowerupCount;

        void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();

        myRigidBody = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindFirstObjectByType<SurfaceEffector2D>();
    }

    void Update()
    {
        if (canControlPlayer)
        {
            RotatePlayer();
            BoostPlayer();
            CalculateFlips();
        }
    }

    void RotatePlayer()
    {
        moveVector = moveAction.ReadValue<Vector2>();
        if (moveVector.x < 0)
        {
            myRigidBody.AddTorque(torqueAmount);
        }
        else if (moveVector.x > 0)
        {
            myRigidBody.AddTorque(-torqueAmount);
        }
    }
    void BoostPlayer()
    {
        moveVector = moveAction.ReadValue<Vector2>();
        if (moveVector.y > 0)
        {
            surfaceEffector2D.speed = boostSpeed;
        }
        else
        {
            surfaceEffector2D.speed = baseSpeed;
        }
    }

    void CalculateFlips()
    {
        float currentRotation = transform.rotation.eulerAngles.z;

        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);
        if (totalRotation > 340 || totalRotation < -340)
        {
            totalRotation = 0;
            scoreManager.AddScore(100);
        }
        previousRotation = currentRotation;
    }

    public void DisableControls()
    {
        canControlPlayer = false;
    }

    public void ActivatePowerup(PowerUp powerUp)
    {
        powerupParticles.Play();
        activePowerupCount++;
        if (powerUp.GetPowerType() == "speed")
        {
            baseSpeed += powerUp.GetValueChange();
            boostSpeed += powerUp.GetValueChange();
        }
        else if (powerUp.GetPowerType() == "torque")
        {
            torqueAmount += powerUp.GetValueChange();
        }
    }
     public void DeactivatePowerup(PowerUp powerUp)
    {
        activePowerupCount--;
        if (activePowerupCount == 0)
        {
            powerupParticles.Stop();
        }

        if (powerUp.GetPowerType() == "speed")
        {
            baseSpeed -= powerUp.GetValueChange();
            boostSpeed -= powerUp.GetValueChange();
        }
        else if (powerUp.GetPowerType() == "torque")
        {
            torqueAmount -= powerUp.GetValueChange();
        }
    }
}
