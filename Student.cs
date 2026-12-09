using System;

namespace StudentRegistryApp
{
    public class Student
    {
        private string _fullName;
        private string _course;
        private int _yearLevel;

        public int StudentId { get; set; }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 100)
                    throw new ArgumentException("Full name is required and must be 100 characters or fewer.");
                _fullName = value.Trim();
            }
        }

        public string Course
        {
            get => _course;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 20)
                    throw new ArgumentException("Course is required and must be 20 characters or fewer.");
                _course = value.Trim().ToUpper();
            }
        }

        public int YearLevel
        {
            get => _yearLevel;
            set
            {
                if (value < 1 || value > 4)
                    throw new ArgumentOutOfRangeException(nameof(YearLevel), "Year level must be between 1 and 4.");
                _yearLevel = value;
            }
        }
    }
}