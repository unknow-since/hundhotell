namespace hundhotell
{
    internal class Meal
    {
        public int hourOfDay;
        public string foodType;
        public string amount;

        public Meal(int tid, string mat, string kilo)
        {
            hourOfDay = tid;
            foodType = mat;
            amount = kilo;
        }
    }


}
