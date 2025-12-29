namespace ECS.RunSystems.InputGroupSystem.Components
{
    public struct PlayerInputComponent
    {
        public float Horizontal;
        public float Vertical;
        public bool FirePressed;
        public bool SuperBeamFirePressed;
        public bool FireHold;
        private float TurnSpeed;
    }
}