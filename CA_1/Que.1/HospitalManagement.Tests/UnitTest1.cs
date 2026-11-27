
using Xunit;

public class SearchStaffTests
{
    [Fact]
    public void SearchStaff_ExistingID_ReturnsTrue()
    {
      
        Program.staffList.Clear();

        Program.staffList.Add(
            new Doctor("John", "D101", "Cardiology", "Heart Specialist")
        );

        
        bool result = Program.SearchStaff("D101");

        
        Assert.True(result);
    }

    [Fact]
    public void SearchStaff_NonExistingID_ReturnsFalse()
    {
       
        Program.staffList.Clear();

        Program.staffList.Add(
            new Doctor("John", "D101", "Cardiology", "Heart Specialist")
        );

       
        bool result = Program.SearchStaff("X999");

      
        Assert.False(result);
    }
}
