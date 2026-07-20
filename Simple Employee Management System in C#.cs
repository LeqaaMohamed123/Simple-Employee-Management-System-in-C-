using System ;

class Employee{
    private string name;
    private int age;
    private double salary;
    
    public string Name{
        get{return name;}
        set{
            if(!string.IsNullOrEmpty(value))
            name = value;
            else 
            Console.WriteLine("Invalid name");
            
        }
    }
    
    
    public int Age{
        get{return age;}
        set{
            if(value >= 18 && value <= 60)
            age=value;
            
            else
            Console.WriteLine("Error enter age btn 18 & 60");}
    }
     public double Salary{
        get{return salary;}
        set{
            if(value >= 0)
            salary = value;
            else 
            Console.WriteLine("Invalid salary");
            }
        }
public Employee()
     {Name = "Unknown";  Age=18;  Salary=0;}
public Employee(string name, int age, double salary)
     {Name = name;  Age=age;  Salary=salary;}

public void DisplayInfo(){
    Console.WriteLine("Name:"+name);
    Console.WriteLine("Age:"+age);
    Console.WriteLine("Salary:"+salary);
}
public void GiveRaise(double amount){
    if (amount > 0)
    Salary+=amount;
    }
}
class program{
    static void Main(){
        //1 إنشاء الكائن الأول (Object 1): باستخدام الـ Default Constructor ثم استدعاء دالة طباعة بياناته.
        Employee emp2 = new Employee();
        //Console.WriteLine(emp2); غلطه ملكش دعووه بيها
        emp2.DisplayInfo();
        Console.WriteLine("========== ");

        //2 إنشاء الكائن الثاني (Object 2): باستخدام الـ Parameterized Constructor ببيانات صحيحة، ثم استدعاء دالة طباعة بياناته.
        Employee emp3 = new Employee( "Anne" ,  33,  100000);
        emp3.DisplayInfo();
        Console.WriteLine("========== ");

        //3 اختبار التحقق (Validation Test): محاولة إنشاء كائن جديد بعمر غير منطقي (مثل 15 سنة) للتأكد من أن الكود سيرفض القيمة ويطبع رسالة الخطأ.
        Employee emp4 = new Employee( "Ralf",  15,  1000);
        emp4.DisplayInfo();
        Console.WriteLine("================ ");

        //4 اختبار زيادة الراتب: استدعاء دالة GiveRaise لتعديل راتب موظف، مع طباعة الراتب قبل الزيادة وبعدها للتأكد من عملها بشكل صحيح.
        
        Console.WriteLine("Be4 raising : " + emp4.Salary);
        emp4.GiveRaise(500);
        Console.WriteLine("after raising : " + emp4.Salary);

    }
}

