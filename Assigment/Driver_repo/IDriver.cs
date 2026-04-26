using Assigment.Models;

namespace Assigment.Driver_repo
{
    public interface IDriver
    {
        public List<Driver> returnalldrivers();
        public void Createdriver(Driver driver);
        public Driver getdriverbyid(int id);
        public void Updatedriver(Driver driver);

    }
}
