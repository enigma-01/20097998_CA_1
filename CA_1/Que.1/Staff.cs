public abstract class Staff
{
  
    public string Name { get; private set; }
    public string StaffID { get; private set; }
    public string Department { get; private set; }

   
    public Staff(string name, string staffID, string department)
    {
        Name = name;
        StaffID = staffID;
        Department = department;
    }


    public abstract void PerformDuty();


    public virtual void DisplayDetails()
    {
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Staff ID: " + StaffID);
        Console.WriteLine("Department: " + Department);
    }
}
