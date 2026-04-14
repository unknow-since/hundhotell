namespace hundhotell
{
    internal class Owner
    {
        public string firstName;
        public string lastName;
        public Address address;

        public Owner(string fname, string lname, Address a)
        {
            firstName = fname;
            lastName = lname;
            address = a;
        }

        public override string ToString()
        { 
            return firstName + " " + lastName + " och bor vid väg " + address;
        }

    }
}
