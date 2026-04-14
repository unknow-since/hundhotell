namespace hundhotell
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DogHotel dogHotel = new DogHotel();
            AddTestData(dogHotel);
            dogHotel.PrintInfo();
            dogHotel.PrintFeedingSchedule();
        }

        static void AddTestData(DogHotel dogHotel)
        {

            Meal testMeal1 = new Meal(7, "kött", "2kg");
            Meal testMeal2 = new Meal(14, "pasta", "500g");
            Meal testMeal3 = new Meal(23, "gröt", "2kg");
            Meal testMeal4 = new Meal(8, "hamburgare", "220g");

            Address address1 = new Address("ukrainsk road", "ukrainsk stad", "ukrainsk 123");
            Address address2 = new Address("mellan väg 72 och 56", "utanför heby", "tält vid rondell");
            Owner owner1 = new Owner("greg", "anderson", address1);
            Owner owner2 = new Owner("peter", "peterson", address2);
            Dog testDog1 = new Dog("fido", "123456", owner1);
            Dog testDog2 = new Dog("lassie", "654321", owner2);
            testDog1.AddMeal(testMeal1);
            testDog1.AddMeal(testMeal2);
            testDog2.AddMeal(testMeal3);
            testDog2.AddMeal(testMeal4);
            dogHotel.SetDog(2, testDog1);
            dogHotel.SetDog(5, testDog2);
        }

    }
}
