using ECS.CommonModule.EntityFactory;

namespace ECS.Services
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