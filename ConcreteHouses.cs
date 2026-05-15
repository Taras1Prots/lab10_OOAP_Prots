namespace lab4
{
    public class GarageHouse : HouseBuilder
    {
        protected override void AddOptionalStructures()
        {
            Log.AppendLine("4. Побудовано прибудований гараж на 2 авто.");
        }
    }

    public class LuxuryHouse : HouseBuilder
    {
        protected override void AddOptionalStructures()
        {
            Log.AppendLine("4. Додано просторий балкон та облаштовано мансарду.");
        }
    }

    public class SimpleHouse : HouseBuilder
    {
        protected override void AddOptionalStructures()
        {
            Log.AppendLine("4. Додаткових конструкцій не передбачено.");
        }
    }
}