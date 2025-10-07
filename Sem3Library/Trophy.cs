using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks.Sources;

namespace Sem3Library
{
    public class Trophy
    {
        private int _id;
        private string _competition;
        private int _year;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }


        public string Competetion
        {
            get { return _competition; }
            set 
            {
                if (value == null)
                    throw new ArgumentNullException("Competition cannot be null. (Competition needs to be atleast 3 characters)");
                if (value.Length < 3)
                    throw new ArgumentOutOfRangeException("Competition must be at least 3 characters.");
                _competition = value;
            }
        }

        public int Year
        {
            get { return _year; }
            set 
            {
                if (value < 1970 || value > 2025)
                    throw new ArgumentOutOfRangeException("Year must be between 1970 and 2025.");
                _year = value;
            }
        }

        public override string ToString()
        {
            return $"Id: {_id}, Competition: {_competition}, Year: {_year}";
        }
    }
}