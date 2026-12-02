using System;

namespace janmatbharat.Models
{
    // OOP: Encapsulation with private fields, public properties, constructors, and method
    public class Voter
    {
        private int _userId;
        private string _fullName;
        private string _email;
        private string _voterIdNumber;
        private string _state;
        private DateTime? _dateOfBirth;
        private string _status;

        public Voter() { }

        public Voter(int userId, string fullName, string email, string voterIdNumber, string state, DateTime? dateOfBirth, string status)
        {
            _userId = userId;
            _fullName = fullName;
            _email = email;
            _voterIdNumber = voterIdNumber;
            _state = state;
            _dateOfBirth = dateOfBirth;
            _status = status;
        }

        public int UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string VoterIdNumber
        {
            get { return _voterIdNumber; }
            set { _voterIdNumber = value; }
        }

        public string State
        {
            get { return _state; }
            set { _state = value; }
        }

        public DateTime? DateOfBirth
        {
            get { return _dateOfBirth; }
            set { _dateOfBirth = value; }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        // Returns formatted display name with Voter ID
        public string GetDisplayName()
        {
            return string.Format("{0} ({1})", _fullName, _voterIdNumber);
        }
    }
}
