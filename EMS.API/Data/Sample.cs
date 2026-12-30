using EMS.API.Models;
namespace EMS.API.Data;

public static class Sample
{
    public static IEnumerable<Employee> Team(string workspace)
    {
        string[] names=["Mira Rao","Daniel Reed","Aisha Khan","Sam Lee","Arjun Das","Priya Shah","Noah Kim","Leah Blake","Ishaan Roy","Maya Patel","Theo Wood","Nina Park"];
        string[] departments=["Engineering","Design","People","Sales","Finance"];
        string[] titles=["Software Engineer","Product Designer","HR Partner","Account Executive","Analyst"];
        for(int i=0;i<names.Length;i++){
            var parts=names[i].Split(' ');
            var j=i%5;
            yield return new Employee { Workspace=workspace,FirstName=parts[0],LastName=parts[1],
                Email=parts[0].ToLowerInvariant()+"@example.com",Phone=$"00000000{i:00}",
                Department=departments[j],Designation=titles[j],Salary=540000+35000*i,
                JoinDate=new DateTime(2023,1,12).AddMonths(i*3),Status=i==2||i==8?"Inactive":"Active"};
        }
    }
}
