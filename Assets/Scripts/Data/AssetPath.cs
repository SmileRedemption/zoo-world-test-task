namespace Data
{
    public static class AssetPath
    {
        private const string Animals = "Prefabs/Animals/";
        
        public static string ForAnimal(AnimalType type) => Animals + type;
    }
}

