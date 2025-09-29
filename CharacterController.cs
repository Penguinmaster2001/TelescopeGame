
using Godot;



public partial class CharacterController : CharacterBody3D
{
    [Export]
    public float WalkSpeed;

    [Export]
    public float RunSpeed;

    [Export]
    public float MaxSpeed;

    [Export]
    public float Acceleration;

    [Export]
    public float Deceleration;

    private Vector3 _movementVel;
    public float Speed { get; private set; }


    [Export]
    private Vector3 _gravity;
    private Vector3 _gravVel;

    [Export]
    private Node3D _cameraRig;
    private Vector3 _cameraRotation;

    [Export]
    private float _mouseSensitivity;

    [Export]
    private float _maxCameraTilt;

    private bool _captureMouse = false;



    public override void _PhysicsProcess(double delta)
    {
        Vector3 frameVelTarget = Vector3.Zero;

        if (Input.IsActionPressed("forward"))
        {
            frameVelTarget += Vector3.Forward;
        }


        if (Input.IsActionPressed("backward"))
        {
            frameVelTarget += Vector3.Back;
        }


        if (Input.IsActionPressed("right"))
        {
            frameVelTarget += Vector3.Right;
        }


        if (Input.IsActionPressed("left"))
        {
            frameVelTarget += Vector3.Left;
        }


        if (Input.IsActionJustPressed("pause"))
        {
            _captureMouse = !_captureMouse;

            if (_captureMouse)
            {
                Input.MouseMode = Input.MouseModeEnum.Captured;
            }
            else
            {
                Input.MouseMode = Input.MouseModeEnum.Visible;
            }
        }


        float speed = WalkSpeed;
        if (Input.IsActionPressed("sprint"))
        {
            speed = RunSpeed;
        }

        frameVelTarget = speed * (Transform.Basis * frameVelTarget.Normalized());

        if (frameVelTarget.LengthSquared() > _movementVel.LengthSquared())
        {
            _movementVel = _movementVel.Lerp(frameVelTarget, Mathf.Clamp((float)delta * Acceleration, 0.0f, 1.0f));
        }
        else
        {
            _movementVel = _movementVel.Lerp(frameVelTarget, Mathf.Clamp((float)delta * Deceleration, 0.0f, 1.0f));
        }

        _gravVel += (float)delta * _gravity;

        Velocity = _movementVel + _gravVel;

        if (MoveAndSlide())
        {
            _gravVel = Vector3.Zero;
        }
    }



    public override void _Input(InputEvent inputEvent)
    {
        if (_captureMouse && inputEvent is InputEventMouseMotion mouseMotionEvent)
        {
            _cameraRotation += -new Vector3(mouseMotionEvent.Relative.Y, mouseMotionEvent.Relative.X, 0.0f) / _mouseSensitivity;
            _cameraRotation = new(Mathf.Clamp(_cameraRotation.X, Mathf.DegToRad(-_maxCameraTilt), Mathf.DegToRad(_maxCameraTilt)), _cameraRotation.Y % Mathf.Tau, 0.0f);

            Rotation = new(0.0f, _cameraRotation.Y, 0.0f);

            _cameraRig.Rotation = new(_cameraRotation.X, 0.0f, 0.0f);
        }
    }
}
