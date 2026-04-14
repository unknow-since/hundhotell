namespace hundhotell
{
    internal class Dog
    {
        public string name;
        public string chipNumber;
        public Owner owner;
        public List<Meal> mealList = new List<Meal>();

        public Dog(string n, string c, Owner o)
        {
            name = n;
            chipNumber = c;
            owner = o;
        }

        public override string ToString()
        {
            return name + " " + chipNumber + ". ägaren heter " + owner;
        }

        public void AddMeal(Meal meal)
        {
            mealList.Add(meal);
        }

    }
}
