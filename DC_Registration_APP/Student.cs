using System;

/***********************************************************************************************************
    Name: Mitchell Jordan
    Date: 10 Dec, 2024
	Description: Validates students information and sets contrutors for admissions
**********************************************************************************************************/

public class Student
{
    private string firstName;
    private string lastName;
    private string sin;
    private string email;
    private string highSchoolGrade;
    private string admissionTestScore;

    /// <summary>
    /// Gets or sets the student's first name.
    /// Ensures the first name is not empty or just whitespace.
    /// </summary>
    public string FirstName
    {
        get => firstName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("First name cannot be empty or whitespace.");
            }
            firstName = value;
        }
    }

    /// <summary>
    /// Gets or sets the student's last name.
    /// Ensures the last name is not empty or just whitespace.
    /// </summary>
    public string LastName
    {
        get => lastName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Last name cannot be empty or whitespace.");
            }
            lastName = value;
        }
    }

    /// <summary>
    /// Gets or sets the student's SIN (Social Insurance Number).
    /// Ensures the SIN is exactly 9 digits and contains only numeric characters.
    /// </summary>
    public string SIN
    {
        get => sin;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 9 || !long.TryParse(value, out _))
            {
                throw new ArgumentException("SIN must be a 9-digit number.");
            }
            sin = value;
        }
    }

    /// <summary>
    /// Gets or sets the student's email.
    /// Ensures the email is not empty and contains "@" symbol to be considered valid.
    /// </summary>
    public string Email
    {
        get => email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
            {
                throw new ArgumentException("Email must be valid and cannot be empty.");
            }
            email = value;
        }
    }

    /// <summary>
    /// Gets or sets the student's high school grade.
    /// Ensures a valid value is selected (non-empty).
    /// </summary>
    public string HighSchoolGrade
    {
        get => highSchoolGrade;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A valid high school grade must be selected.");
            }
            highSchoolGrade = value;
        }
    }

    /// <summary>
    /// Gets or sets the student's admission test score.
    /// Ensures a valid value is selected (non-empty).
    /// </summary>
    public string AdmissionTestScore
    {
        get => admissionTestScore;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A valid admission test score must be selected.");
            }
            admissionTestScore = value;
        }
    }

    /// <summary>
    /// Constructor for Student class. Initializes a new student with provided values.
    /// </summary>
    public Student(string firstName, string lastName, string sin, string email, string highSchoolGrade, string admissionTestScore)
    {
        FirstName = firstName;
        LastName = lastName;
        SIN = sin;
        Email = email;
        HighSchoolGrade = highSchoolGrade;
        AdmissionTestScore = admissionTestScore;
    }

    public Student() { }
}

public class Admission
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string SIN { get; set; }
    public string Email { get; set; }
    public string HighSchoolGrade { get; set; }
    public string AdmissionTestScore { get; set; }
    public string CampusLocation { get; set; }
    public string ProgramName { get; set; }

    /// <summary>
    /// Constructor for Admission class. Initializes a new admission with provided details.
    /// </summary>
    public Admission(string firstName, string lastName, string sin, string email, string highSchoolGrade, string admissionTestScore, string campusLocation, string programName)
    {
        FirstName = firstName;
        LastName = lastName;
        SIN = sin;
        Email = email;
        HighSchoolGrade = highSchoolGrade;
        AdmissionTestScore = admissionTestScore;
        CampusLocation = campusLocation;
        ProgramName = programName;
    }
}

public class NewAdmission
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string SIN { get; set; }
    public string Email { get; set; }
    public string HighSchoolGrade { get; set; }
    public string AdmissionTestScore { get; set; }
    public string CampusLocation { get; set; }
    public string ProgramName { get; set; }

    /// <summary>
    /// Constructor for NewAdmission class. Initializes a new admission with the student's details.
    /// </summary>
    public NewAdmission(string firstName, string lastName, string sin, string email, string highSchoolGrade, string admissionTestScore, string campusLocation, string programName)
    {
        FirstName = firstName;
        LastName = lastName;
        SIN = sin;
        Email = email;
        HighSchoolGrade = highSchoolGrade;
        AdmissionTestScore = admissionTestScore;
        CampusLocation = campusLocation;
        ProgramName = programName;
    }
}
