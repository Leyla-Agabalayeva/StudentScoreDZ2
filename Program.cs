string[] studentNames = new string[100];
int[] studentAges = new int[100];
int[,] studentGrades = new int[100, 5]; 
int studentCount = 0;
while (true)
{
    Console.WriteLine("----Operator Menu------");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. Show all students");
    Console.WriteLine("3. Calculate student's GPA");
    Console.WriteLine("4. Show Highest GPA");
    Console.WriteLine("5. Sort Students by GPA");
    Console.WriteLine("6. Remove Student");
    Console.WriteLine("7. Sort Students by Age");
    Console.WriteLine("8. Exit");
    Console.Write("Select an option (1-8): ");
    string choice = Console.ReadLine();
    switch (choice)
    {
        case "1": AddStudent(); break;
        case "2": ShowAll(); break;
        case "3": ShowAverageByIndex(); break;
        case "4": ShowBestStudent(); break;
        case "5": SortStudents(); break;
        case "6": DeleteStudent(); break;
        case "7": FilterByAge(); break;
        case "8": return;
        default: Console.WriteLine("Invalid option. Please try again."); break;
    }
}
double CalculateGPA(int index)
{
    int total = 0;
    for (int i = 0; i < 5; i++)
    {
        total += studentGrades[index, i];
    }
    return total / 5.0;
}
void DisplayStudentInfo(int index)
{
    Console.Write($"[{index}] Name: {studentNames[index]}, Age: {studentAges[index]}, Grades: ");
    for (int i = 0; i < 5; i++)
    {
        Console.Write($"{studentGrades[index, i]} ");
    }
    Console.WriteLine($", GPA: {CalculateGPA(index):F2}");
}
void AddStudent()
{
    if (studentCount >= studentNames.Length)
    {
        Console.WriteLine("Student list is full. Cannot add more students.");
        return;
    }
    Console.Write("Enter student name: ");
    string name = Console.ReadLine();
    int age;
    do
    {
        Console.Write("Enter student age (0-150): ");
    } while (!int.TryParse(Console.ReadLine(), out age) || age < 0 || age > 150);
    Console.WriteLine("Enter 5 grades (0-100):");
    for (int i = 0; i < 5; i++)
    {
        do
        {
            Console.Write($"Grade {i + 1}: ");
        } while (!int.TryParse(Console.ReadLine(), out studentGrades[studentCount, i]) ||
                 studentGrades[studentCount, i] < 0 || studentGrades[studentCount, i] > 100);
    }
    studentNames[studentCount] = name;
    studentAges[studentCount] = age;
    studentCount++;

    Console.WriteLine("Student added successfully!");
}

void ShowAll()
{
    if (studentCount == 0)
    {
        Console.WriteLine("No students to display.");
        return;
    }
    for (int i = 0; i < studentCount; i++)
    {
        DisplayStudentInfo(i);
    }
}
 void ShowAverageByIndex()
{
    if (studentCount == 0)
    {
        Console.WriteLine("No students available.");
        return;
    }
    ShowAll(); 
    Console.Write("Enter student index to calculate GPA: ");
    if (!int.TryParse(Console.ReadLine(), out int index) || index < 0 || index >= studentCount)
    {
        Console.WriteLine("Invalid index.");
        return;
    }
    double gpa = CalculateGPA(index);
    Console.WriteLine($"Student {studentNames[index]} GPA: {gpa:F2}");
}

void ShowBestStudent()
{
    if (studentCount == 0)
    {
        Console.WriteLine("No students available.");
        return;
    }
    int highestIndex = 0;
    double highestGPA = CalculateGPA(0);
    for (int i = 1; i < studentCount; i++)
    {
        double gpa = CalculateGPA(i);
        if (gpa > highestGPA)
        {
            highestGPA = gpa;
            highestIndex = i;
        }
    }
    Console.WriteLine("Student with the highest GPA:");
    DisplayStudentInfo(highestIndex);
}

void SortStudents()
{
    if (studentCount == 0)
    {
        Console.WriteLine("No students to sort.");
        return;
    }
    for (int i = 0; i < studentCount - 1; i++)
    {
        for (int j = 0; j < studentCount - i - 1; j++)
        {
            if (CalculateGPA(j) < CalculateGPA(j + 1))
            {
                swapStudents(j, j + 1);
            }    
        }
    }
    Console.WriteLine("Students sorted by GPA in descending order.");
    ShowAll();
}
void swapStudents(int a, int b)
{
    string tempName = studentNames[a];
    studentNames[a] = studentNames[b];
    studentNames[b] = tempName;

    int tempAge = studentAges[a];
    studentAges[a] = studentAges[b];
    studentAges[b] = tempAge;

    for (int i = 0; i < 5; i++)
    {
        int tempGrade = studentGrades[a, i];
        studentGrades[a, i] = studentGrades[b, i];
        studentGrades[b, i] = tempGrade;
    }
}

void DeleteStudent()
{
 if(studentCount == 0)
 {
        Console.WriteLine("No students to remove."); 
        return; 
 }
 ShowAll();
    Console.Write("Enter the index of the student to remove: ");
    int index = int.Parse(Console.ReadLine());
    if (index < 0 || index >= studentCount)
    {
        Console.WriteLine("Invalid index.");
        return;
    }
    for (int i = index; i < studentCount-1; i++)
    {
        studentNames[i] = studentNames[i + 1];
        studentAges[i] = studentAges[i + 1];
        for (int j = 0; j < 5; j++)
        {
            studentGrades[i, j] = studentGrades[i + 1, j];
        }
    }
    studentCount--;
    if (studentCount < studentNames.Length)
    {
        studentNames[studentCount] = null;
        studentAges[studentCount] = 0;
        for (int j = 0; j < 5; j++)
        {
            studentGrades[studentCount, j] = 0;
        }
    }
    Console.WriteLine("Student removed successfully.");
}
void FilterByAge()
{
    if (studentCount == 0)
    {
        Console.WriteLine("No students to filter.");
        return;
    }
    Console.Write("Enter min age: ");
    if (!int.TryParse(Console.ReadLine(), out int minAge) || minAge < 0)
    {
        Console.WriteLine("Not enought age!");
        return;
    }

    Console.Write("Enter max age: ");
    if (!int.TryParse(Console.ReadLine(), out int maxAge) || maxAge < minAge)
    {
        Console.WriteLine("you are too old!");
        return;
    }
    Console.WriteLine($"Students aged between {minAge} and {maxAge}:");
    bool found = false;
    for (int i = 0; i < studentCount; i++)
    {
        if (studentAges[i] >= minAge && studentAges[i] <= maxAge)
        {
            DisplayStudentInfo(i);
            found = true;
        }
    }
    if (!found)
    {
        Console.WriteLine("No students found in the specified age range.");
    }
}