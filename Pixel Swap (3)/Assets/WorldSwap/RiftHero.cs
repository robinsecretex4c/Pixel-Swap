using UnityEngine;

namespace PixelSwap
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class RiftHero : SwapHero
    {
        [SerializeField] private RiftHeroCamera followCamera;
        [SerializeField] private Material mobMaterial;
        private CharacterController controller;
        private float vertical;

        protected override void Awake()
        {
            base.Awake();
            controller = GetComponent<CharacterController>();
            GameObject mob = Resources.Load<GameObject>("PixelSwap/Mob1");
            if (mob == null || mobMaterial == null)
            {
                Debug.LogError("Pixel Swap: modele ou materiau de Mob 1 introuvable.");
                return;
            }

            Transform model = Instantiate(mob, Visual).transform;
            Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers)
                renderer.sharedMaterial = mobMaterial;
        }

        private void Update()
        {
            if (IsTransitioning)
                return;
            if (transform.position.y < -2.5f || SwapInput.ResetPressed)
            {
                controller.enabled = false;
                transform.position = Spawn;
                Visual.localRotation = Quaternion.identity;
                vertical = 0f;
                controller.enabled = true;
                return;
            }

            Vector2 input = SwapInput.Move();
            Quaternion rotation = Quaternion.Euler(0f, followCamera.Yaw, 0f);
            Vector3 movement = rotation * new Vector3(input.x, 0f, input.y);
            if (movement.sqrMagnitude > .004f)
                Visual.rotation = Quaternion.RotateTowards(Visual.rotation, Quaternion.LookRotation(movement), 720f * Time.deltaTime);
            if (controller.isGrounded && vertical <= 0f)
                vertical = SwapInput.JumpPressed ? 8.9f : -2f;
            vertical -= 23f * Time.deltaTime;
            controller.Move((movement * 6.6f + Vector3.up * vertical) * Time.deltaTime);
        }

        protected override void FacePortal(Vector3 doorway)
        {
            Vector3 direction = doorway - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > .001f)
                Visual.rotation = Quaternion.LookRotation(direction);
        }

        protected override void SetPhysicsActive(bool active)
        {
            vertical = 0f;
            controller.enabled = active;
        }
    }
}
