namespace hundhotell
{
    internal class Address
    {
        public string gatuAdress;
        public string stad;
        public string postnummer;

        public Address(string road, string city, string postnumber)
        {
            gatuAdress = road;
            stad = city;
            postnummer = postnumber;
        }

        public override string ToString()
        { 
            return gatuAdress + " i staden " + stad + " och har postnumret " + postnummer;
        }


    }
}
