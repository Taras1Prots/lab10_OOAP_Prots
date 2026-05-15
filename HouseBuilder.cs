using System.Text;

namespace lab4
{
    public abstract class HouseBuilder
    {
        protected StringBuilder Log = new StringBuilder();


        public string BuildHouse()
        {
            Log.Clear();
            BuildFoundations();
            BuildWalls();
            BuildSecondFloor();
            AddOptionalStructures(); 
            return Log.ToString();
        }

        private void BuildFoundations() => Log.AppendLine("1. Залито фундамент для 2-поверхового будинку.");
        private void BuildWalls() => Log.AppendLine("2. Зведено стіни першого поверху.");
        private void BuildSecondFloor() => Log.AppendLine("3. Зведено стіни другого поверху та дах.");

        protected abstract void AddOptionalStructures();
    }
}