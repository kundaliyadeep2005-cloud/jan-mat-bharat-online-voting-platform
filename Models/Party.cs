namespace janmatbharat.Models
{
    // OOP: Encapsulation with private fields, public properties, constructors, and method
    public class Party
    {
        private int _partyId;
        private string _partyName;
        private string _shortName;

        public Party() { }

        public Party(int partyId, string partyName, string shortName)
        {
            _partyId = partyId;
            _partyName = partyName;
            _shortName = shortName;
        }

        public int PartyId
        {
            get { return _partyId; }
            set { _partyId = value; }
        }

        public string PartyName
        {
            get { return _partyName; }
            set { _partyName = value; }
        }

        public string ShortName
        {
            get { return _shortName; }
            set { _shortName = value; }
        }

        // Returns formatted party label
        public string GetLabel()
        {
            return string.Format("{0} ({1})", _partyName, _shortName);
        }
    }
}
