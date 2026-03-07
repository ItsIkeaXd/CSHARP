using System;

namespace CSharpJumpDemo
{
    public class Player
    {
        public float JumpStrength { get; }
        public bool IsGrounded { get; private set; }
        public float VerticalVelocity { get; private set; }
        public float PositionY { get; private set; }

        public Player(float jumpStrength)
        {
            JumpStrength = jumpStrength;
            IsGrounded = true;
            VerticalVelocity = 0f;
            PositionY = 0f;
        }

        public void Jump()
        {
            if (!IsGrounded)
            {
                return;
            }

            VerticalVelocity = JumpStrength;
            IsGrounded = false;
        }

        public void Update(float gravity, float deltaTime)
        {
            if (IsGrounded)
            {
                return;
            }

            VerticalVelocity -= gravity * deltaTime;
            PositionY += VerticalVelocity * deltaTime;

            if (PositionY <= 0f)
            {
                PositionY = 0f;
                Land();
            }
        }

        private void Land()
        {
            IsGrounded = true;
            VerticalVelocity = 0f;
        }
    }

    public static class Program
    {
        public static void Main()
        {
            var player = new Player(jumpStrength: 8f);
            const float gravity = 9.8f;
            const float deltaTime = 0.1f;

            Console.WriteLine("Press Enter to jump.");
            Console.ReadLine();

            player.Jump();

            while (!player.IsGrounded)
            {
                player.Update(gravity, deltaTime);
                Console.WriteLine($"Y={player.PositionY:0.00}, V={player.VerticalVelocity:0.00}");
            }

            Console.WriteLine("Landed.");
        }
    }
}
