using FactorySimulation.Engine;

namespace FactorySimulation
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            SimulationEngine engine = new SimulationEngine();
            engine.Run();
        }
    }
}