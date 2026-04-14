namespace hundhotell
{
    internal class DogHotel
    {
        public Dog[] dogArray = new Dog[10];

        public void SetDog(int cageNumber, Dog dog)
        {
           dogArray[cageNumber] = dog;
        }

        public Dog GetDog(int cageNumber)
        {
            return dogArray[cageNumber];
        }

        public void PrintInfo()
        {
            for (int i = 0; i < dogArray.Length; i++)
            {
                if (dogArray[i] != null)
                {
                    Console.WriteLine(dogArray[i] + ". " + dogArray[i].name + " är i bur " + i);
                }
            }

            
        }

        public void PrintFeedingSchedule()
        {
            for(int i = 0; i <= 23; i++)
            {
                Console.WriteLine("tid: kl " + i);
                for (int j = 0; j < dogArray.Length; j++)
                {
                    if (dogArray[j] != null)
                    {
                        Dog dog = dogArray[j];

                        for (int k = 0; k < dog.mealList.Count; k++)
                        {
                            Meal m = dog.mealList[k];

                            if (m != null && m.hourOfDay == i)
                            {
                                Console.WriteLine("bur " + j + " - " + dog.name + ": " + dog.mealList[k].foodType + " " + dog.mealList[k].amount);
                            }

                        }
                    }
                }

                
            }
        }

    }
}
