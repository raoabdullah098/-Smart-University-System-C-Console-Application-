using System;
public class person
{
    public string name;
    private int age;
    
    public int Studentage
    {
        set
        {
            if(value>=18 && value <=60)
            {
                age=value;
                Console.WriteLine("You Are valid For Scholarship Program");
            }
            else
            {
                age=18;
            }
        }
        get
        {
            return age;
        }
    }
    public person(string stdname, int stdage)
    {
        name=stdname;
        Studentage=stdage;
    }
}
public class student: person 
{
    public string course;
    public int marks;
    
    public int studentmarks
    {
        set
        {
            if(value>=0 && value<=100)
            {
                marks=value;
            }
            else
            {
                marks=0;
            }
        }
        get
        {
            return marks;
        }
    }
    
    public student(string stdname, int stdage, string stdcourse, int stdmarks)
    : base(stdname,stdage)
    {
        course=stdcourse;
        studentmarks=stdmarks;
    }
    
    public void grades()
    {
        if(marks>=80)
        {
            Console.WriteLine("YOUR GRADE IS 'A' ");
        }
        else if(marks>=60 && marks<80)
        {
            Console.WriteLine("YOUR GRADE IS 'B' ");
        }
        else
        {
            if(marks>=40 && marks<60)
            {
                Console.WriteLine("YOUR GRADE IS 'C' ");
            }
            else
            {
                Console.WriteLine("YOU ARE FAILED ");
            }
        }
    }
}

public class scholarshipstudent : student
{
    public  double scholarshipamount;
    
    public void Select()
    {
        if(marks>=80)
        {
            Console.WriteLine("Congratulation You Are Selected For  Scholarship Program");
        }
        else
        {
            Console.WriteLine("No scolarship your marks is low");
        }
    }
    
    public scholarshipstudent(string stdname,int stdage,string stdcourse ,int marks,double stdscholarship)
    : base(stdname,stdage,stdcourse,marks)
    {
        scholarshipamount=stdscholarship;
    }
}
public class program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("ENTER STUDENT NAME:");
        string name=Console.ReadLine();
        
        Console.WriteLine("ENTER STUDENT AGE:");
        int age=Convert.ToInt32(Console.ReadLine());
        
        Console.WriteLine("ENTER COURSE NAME:");
        string course=Console.ReadLine();
        
        Console.WriteLine("ENTER STUDENT MARKS:");
        int marks=Convert.ToInt32(Console.ReadLine());
        
        Console.WriteLine("ENTER SCHOLARSHIP AMOUNT:");
        double scholarshipamount=Convert.ToInt32(Console.ReadLine());
        
        Console.WriteLine("==============SMART UNIVERSITY SYSTEM==============");
        
        scholarshipstudent s = new scholarshipstudent(name
        ,age,course,marks,scholarshipamount);
        
        Console.WriteLine($"YOUR NAME:{s.name}");
        Console.WriteLine($"YOUR AGE :{s.Studentage}");
        Console.WriteLine($"COURSE NAME :{s.course}");
        Console.WriteLine($"YOUR MARKS :{s.studentmarks}");
        Console.WriteLine($"SCHOLORSHIP AMOUNT :{s.scholarshipamount}");
        s.grades();
        s.Select();
    }
}
