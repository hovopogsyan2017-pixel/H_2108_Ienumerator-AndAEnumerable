using System.Collections;

namespace EnumeratorAndEnumerable;

    public class Student : IEnumerable
{
    public string Name { get; set; }
    public int Unit { get; set; }

    public Student(string name, int unit)
    {
        Name = name;
        Unit = unit;
    }

    public Student[] student = new Student[6];

    public Student() 
    {
        student[0] = new Student("Hamo", 15);
        student[1] = new Student("Gago", 14);
        student[2] = new Student("Melo", 18);
        student[3] = new Student("Rshtun", 19);
        student[4] = new Student("Minas", 20);
        student[5] = new Student("Hambardzum", 20);
    } 

        


    public IEnumerator GetEnumerator()
        => new CustomEnumerator(student);



    }

