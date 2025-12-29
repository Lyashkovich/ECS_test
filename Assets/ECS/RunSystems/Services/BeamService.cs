using ECS.ECSCommon.EntityFactory;

namespace ECS.RunSystems.Services
{
    public class BeamService
    {
        public readonly BeamFactory BeamFactory;

        public BeamService(BeamFactory beamFactory)
        {
            BeamFactory = beamFactory;
        }
    }
}