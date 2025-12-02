using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private KeyCode leftKey = KeyCode.A;
    [SerializeField] private KeyCode rightKey = KeyCode.D;
    [SerializeField] private KeyCode thrustKey = KeyCode.W;
    [SerializeField] private KeyCode fireKey = KeyCode.Space;

    private ProtoWorld _world;

    // Инжектим мир один раз (или через сервис-локатор)
    public void Init(ProtoWorld world)
    {
        _world = world;
    }

    private void Update()
    {
        if (_world == null)
        {
            return;
        }


        var playerAspect = (PlayerAspect)_world.Aspect(typeof(PlayerAspect));

        foreach (var entity in playerAspect.Tag)
        {
            ref var input = ref playerAspect.Input.Input.Get(entity);

            input.Horizontal = (Input.GetKey(leftKey) ? -1f : 0f) + (Input.GetKey(rightKey) ? 1f : 0f);
            input.Vertical = Input.GetKey(thrustKey) ? 1f : 0f;
            input.FireHold = Input.GetKey(fireKey);
            input.FirePressed = Input.GetKeyDown(fireKey);

            break;
        }
    }
}